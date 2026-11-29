using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Media;
using System.Windows.Threading;
using HelixToolkit.SharpDX.Core;
using HelixToolkit.SharpDX.Core.Model.Scene;
using HelixToolkit.SharpDX.Core.Model.Scene2D;
using HelixToolkit.SharpDX.Core.Native;
using HelixToolkit.SharpDX.Core.Utilities;
using Silk.NET.Direct3D12;

[assembly: System.Reflection.AssemblyMetadata("WpfTransportPhases",
    "stable-output-write-lock-before-copy; publish.begin -> write lock -> copy.begin -> copy.ready -> dirty -> unlock -> published; " +
    "same-tick copy wait up to 2 ms (copy.wait.begin) unless AppContext switch SilkToolkit.Wpf.DisableSameTickPublication")]

namespace HelixToolkit.Wpf.SharpDX.Controls;

/// <summary>Owns one demand-driven D3D12 scene and its nonblocking WPF publication transport.</summary>
/// <remarks>The canvas, application scene and external effects manager are borrowed.</remarks>
internal sealed unsafe class D3D12WpfPresentation : IDisposable {
    /// <summary>Separates native generation counters across replacement presentation owners.</summary>
    private readonly Guid flightOwner = Guid.NewGuid();
    /// <summary>Bounds explicit drains and actual GPU/copy progress.</summary>
    private static readonly TimeSpan CompletionTimeout = TimeSpan.FromSeconds(5);

    /// <summary>The AppContext switch that restores one nonwaiting copy poll per dispatcher opportunity.</summary>
    /// <remarks>Set it in the application's runtimeconfig, for example when a remote session shows problems.</remarks>
    internal const string DisableSameTickPublicationSwitch = "SilkToolkit.Wpf.DisableSameTickPublication";

    /// <summary>Bounds the dispatcher wait for a just submitted D3D11 copy.</summary>
    internal static readonly TimeSpan CopyWaitBudget = TimeSpan.FromMilliseconds(2);

    /// <summary>Gets or sets whether a just submitted copy is awaited briefly so that it publishes in the same callback.</summary>
    /// <remarks>Each owner reads the switch once; tests set it directly. Disabled, every opportunity polls once.</remarks>
    internal bool SameTickPublication { get; set; } =
        !AppContext.TryGetSwitch(DisableSameTickPublicationSwitch, out var disabled) || !disabled;

    /// <summary>The borrowed actual viewport and scene-demand consumer.</summary>
    private readonly Viewport3DX viewport;

    /// <summary>The borrowed WPF publication boundary.</summary>
    private readonly DPFCanvas canvas;

    /// <summary>The hardware policy retained across native recreation.</summary>
    private readonly SilkDriverType driverType;

    /// <summary>The shared thread-safe demand coordinator.</summary>
    private readonly D3D12RenderDemand demand;

    /// <summary>Advances accepted transport independently of composition ticks and retires inactive ownership.</summary>
    private readonly DispatcherTimer serviceTimer;

    /// <summary>Allows headless owner tests to control native transport completion without a hardware bridge.</summary>
    private readonly Func<bool, bool>? transportService;

    /// <summary>The cached Scene2D repaint notification.</summary>
    private readonly Action invalidateScene2D;

    /// <summary>Reuses the callback for disposal requested from inside a scene update.</summary>
    private readonly Action disposeViewport;

    /// <summary>Retains at most one deferred disposal operation after recording unwinds.</summary>
    private DispatcherOperation? deferredDisposal;

    /// <summary>The currently subscribed Scene2D roots.</summary>
    private readonly FastList<SceneNode2D> roots2D = [];

    /// <summary>The sole owned D3D12 device.</summary>
    private SilkD3D12Device? device;

    /// <summary>The weak registry membership of the current native generation.</summary>
    private D3D12PresentationDeviceRecovery? recoveryRegistration;

    /// <summary>Retains the removed singleton barrier until all productive peer generations have retired.</summary>
    private D3D12PresentationDeviceRecovery? recoveryBarrier;

    /// <summary>The retained callback for synchronous native discovery and retirement.</summary>
    private readonly Action retireRemovedDevice;

    /// <summary>The retained error boundary for asynchronous device discovery and peer retirement.</summary>
    private readonly Action queuedDeviceRemoval;

    /// <summary>The sole owned native submission queue.</summary>
    private SilkD3D12CommandQueue? queue;

    /// <summary>The reusable owned command allocator/list.</summary>
    private SilkD3D12CommandContext? commands;

    /// <summary>The fence protecting every renderer allocation.</summary>
    private SilkD3D12Fence? fence;

    /// <summary>The owned interop allocations borrowing the same device.</summary>
    private D3D12ImageInteropBridge? bridge;

    /// <summary>The owned common scene recorder.</summary>
    private D3D12FrameRenderer? renderer;

    /// <summary>The last actual presentation HWND used by the D3D9 device.</summary>
    private nint nativeHandle;

    /// <summary>The allocated source width.</summary>
    private uint width;

    /// <summary>The allocated source height.</summary>
    private uint height;

    /// <summary>The effective scale of the last requested scene.</summary>
    private float dpiScale;

    /// <summary>The native fence that must complete before command/resource reuse.</summary>
    private ulong pendingFence;

    /// <summary>Ensures one progress warning per frame after one second without GPU completion.</summary>
    private bool pendingFenceReported;

    /// <summary>Monotonic time of the last slow queue submission warning.</summary>
    private long lastSubmissionLog;

    /// <summary>Whether that fence belongs to an accepted scene submission.</summary>
    private bool pendingScene;

    /// <summary>The accepted serial currently in transport, or zero when idle.</summary>
    private ulong transportSerial;

    /// <summary>Whether the current serial has entered its D3D11 copy.</summary>
    private bool copyStarted;

    /// <summary>The start of the outstanding GPU stage.</summary>
    private TimeSpan stageStarted;

    /// <summary>The last fully published surface, retained for frontbuffer rebinding.</summary>
    private nint publishedSurface;

    /// <summary>The serial of that retained image.</summary>
    private ulong publishedSerial;

    /// <summary>The completions already delivered to the viewport.</summary>
    private ulong notifiedCompletions;

    /// <summary>Retains the actual recorder result for the serial whose transport is being observed.</summary>
    private int lastFrameDraws;

    /// <summary>Marks resources whose recorded state must be discarded before another frame.</summary>
    private bool recreateRequested;

    /// <summary>Protects allocations after execution without a successful completion signal.</summary>
    private bool unfencedExecution;

    /// <summary>Rejects nested frame preparation and completion callbacks.</summary>
    private bool updating;

    /// <summary>Prevents application/native disposal while node hooks still record into borrowed resources.</summary>
    private bool recording;

    /// <summary>Retains a disposal request until the current CPU recording stack has unwound.</summary>
    private bool disposeRequested;

    /// <summary>Stops new submissions during an explicit, retryable teardown.</summary>
    private bool stopping;

    /// <summary>Records successful drain, image unlock/detachment and bridge retirement for disposal retry.</summary>
    private bool disposalPrepared;

    /// <summary>The last automatic WPF timestamp already processed.</summary>
    private TimeSpan lastRenderingTime;

    /// <summary>Whether an automatic timestamp has been observed in this active interval.</summary>
    private bool hasRenderingTime;

    /// <summary>The optional explicit-capture allocation retained through native completion.</summary>
    private SilkD3D12Resource? captureReadback;

    /// <summary>The native row layout of the explicit capture.</summary>
    private PlacedSubresourceFootprint captureFootprint;

    /// <summary>The native byte count of the explicit capture.</summary>
    private ulong captureBytes;

    /// <summary>Gets the borrowed publication canvas.</summary>
    internal DPFCanvas Canvas => canvas;

    /// <summary>Gets whether native resources have been initialized.</summary>
    internal bool IsInitialized => bridge is not null;

    /// <summary>Gets the existing device for dispatcher-bound diagnostics without initializing presentation.</summary>
    internal SilkD3D12Device? DiagnosticDevice => IsInitialized && device?.IsDisposed == false ? device : null;

    /// <summary>Gets the LUID used to bind both interop devices, or null before successful bridge creation.</summary>
    internal long? DiagnosticInteropAdapterLuid => bridge?.AdapterLuid;

    /// <summary>Observes initialized scene eligibility without advancing native or publication work.</summary>
    internal bool IsRenderReady => bridge is not null && CanRecordScene(false);

    /// <summary>Reads a live allocation only when the canvas still describes the same handle and dimensions.</summary>
    /// <param name="pixelWidth">Receives the allocated source width, or zero when unavailable.</param>
    /// <param name="pixelHeight">Receives the allocated source height, or zero when unavailable.</param>
    /// <param name="scale">Receives the coherent canvas scale, or zero when unavailable.</param>
    /// <returns>Whether current canvas coordinates map to the retained allocation without resizing it.</returns>
    internal bool TryGetPresentationMetrics(out uint pixelWidth, out uint pixelHeight, out float scale) {
        pixelWidth = pixelHeight = 0;
        scale = 0;
        if (IsDisposed || stopping || recreateRequested || viewport.IsDisposed || !viewport.OwnsWpfPresentation(this) ||
            bridge is null || !canvas.IsActive || nativeHandle != canvas.NativeHandle ||
            width == 0 || height == 0 || width != canvas.PixelWidth || height != canvas.PixelHeight)
            return false;
        var currentScale = canvas.EffectiveDpiScale;
        if (!(currentScale > 0) || !float.IsFinite(currentScale)) return false;
        pixelWidth = width;
        pixelHeight = height;
        scale = currentScale;
        return true;
    }

    /// <summary>Gets whether an accepted frame still owns rendering, copying or unpublished output.</summary>
    internal bool HasPendingTransport => pendingFence != 0 || unfencedExecution || transportSerial != 0;

    /// <summary>Gets whether accepted GPU or cross-device copy work still borrows the current generation.</summary>
    internal bool HasPendingGpuWork {
        get {
            if (device is not null && device.GetDeviceRemovedReason() < 0) {
                recoveryBarrier ??= recoveryRegistration;
                recoveryRegistration?.RequestRemoval();
                OnDeviceRemoval();
                return device is not null;
            }

            return unfencedExecution || (pendingFence != 0 && fence!.CompletedValue < pendingFence) ||
                   (bridge is { IsCopyPending: true } copying && !copying.IsCopyComplete);
        }
    }

    /// <summary>Gets the current native generation.</summary>
    internal ulong Generation { get; private set; }

    /// <summary>Gets the number of accepted scene submissions across generations.</summary>
    internal ulong SubmittedFrames { get; private set; }

    /// <summary>Gets the number of GPU-completed scene frames across generations.</summary>
    internal ulong CompletedFrames { get; private set; }

    /// <summary>Gets the number of native copy submissions across generations.</summary>
    internal ulong CopiedFrames { get; private set; }

    /// <summary>Gets the number of new images published, excluding rebinding.</summary>
    internal ulong PublishedFrames { get; private set; }

    /// <summary>Gets the number of retained-image rebindings.</summary>
    internal ulong ReboundFrames { get; private set; }

    /// <summary>Gets the actual retained scene context.</summary>
    internal RenderContext? RenderContext => renderer?.RenderContext;

    /// <summary>Gets the actual prepared hierarchy when initialized.</summary>
    internal FastList<KeyValuePair<int, SceneNode>>? PerFrameFlattenedScene => renderer?.PerFrameFlattenedScene;

    /// <summary>Gets the canonical straight-BGRA capture produced only by an explicit request.</summary>
    internal D3D12CapturedFrame? LastCapturedFrame { get; private set; }

    /// <summary>Gets the accepted serial whose explicit readback completed, or zero after a new capture attempt.</summary>
    internal ulong CapturedSerial { get; private set; }

    /// <summary>Gets whether final native teardown completed.</summary>
    internal bool IsDisposed { get; private set; }

    /// <summary>Gets whether application scene callbacks currently borrow this owner's open commands.</summary>
    internal bool IsRecording => recording;

    /// <summary>Gets whether any frame, transport or completion callback is active on this owner's stack.</summary>
    internal bool IsUpdating => updating;

    /// <summary>Completes submitted work before an external manager synchronously frees borrowed resources.</summary>
    /// <remarks>This lifecycle operation may run inside camera or scene callbacks; it never releases open CPU recording.</remarks>
    internal void DrainSubmittedWorkForManagerDisposal() {
        canvas.Dispatcher.VerifyAccess();
        if (device is null || device.Handle->GetDeviceRemovedReason() < 0) return;
        var drain = queue!.Signal(fence!);
        fence!.Wait(drain, CompletionTimeout);
    }

    /// <summary>Retires scene and transport resources before an external manager changes its attachment lifetime.</summary>
    /// <param name="reason">The known lifecycle boundary, retained only for bounded diagnostics.</param>
    /// <exception cref="InvalidOperationException">A frame callback is still active.</exception>
    /// <exception cref="TimeoutException">The WPF surface could not be detached; ownership is retained.</exception>
    internal void RetireSceneResources(string reason = "manager-retirement") {
        canvas.Dispatcher.VerifyAccess();
        ObjectDisposedException.ThrowIf(IsDisposed || stopping, this);
        if (updating) throw new InvalidOperationException("Scene resources cannot retire inside an active frame callback.");
        RequestRecreation(reason);
        if (device is null) {
            recreateRequested = false;
            return;
        }

        updating = true;
        try {
            _ = ServiceTransport(true);
            if (device is not null)
                throw new TimeoutException("The WPF surface remains bound; scene resources are retained for retry.");
        } finally {
            updating = false;
        }
    }

    /// <summary>Requests generation replacement at a quiescent and detached native boundary.</summary>
    /// <param name="reason">The toolkit-owned constant identifying the existing request boundary.</param>
    internal void RequestRecreation(string reason = "explicit") {
        canvas.Dispatcher.VerifyAccess();
        ObjectDisposedException.ThrowIf(IsDisposed || stopping, this);
        SetRecreationRequested(reason);
        demand.RequestRecovery();
    }

    /// <summary>Records only the first request of an existing generation without changing retirement or demand.</summary>
    /// <param name="reason">The toolkit-owned constant describing the observed trigger.</param>
    private void SetRecreationRequested(string reason) {
        if (!recreateRequested) ObserveRecreationRequest(reason);
        recreateRequested = true;
    }

    /// <summary>Appends known request state to the existing bounded recorder, excluding initial resource creation.</summary>
    /// <param name="reason">The toolkit-owned constant describing the observed trigger.</param>
    private void ObserveRecreationRequest(string reason) {
        if (bridge is null || Generation == 0 || !viewport.FlightRecorder.IsRecording) return;
        var state = new FlightRecreationState(reason, width, height, canvas.PixelWidth, canvas.PixelHeight,
            nativeHandle != canvas.NativeHandle, canvas.NativeHandle != 0,
            canvas.IsActive, canvas.IsLoaded, canvas.IsVisible, canvas.EffectiveDpiScale);
        viewport.FlightRecorder.RecordEvent(Generation, viewport.PublicationObservation.Frame,
            "recreate.request", presentationOwner: flightOwner, recreation: state);
    }

    /// <summary>Connects retained canvas callbacks without creating a second render loop or native device.</summary>
    /// <param name="viewport">The borrowed viewport supplying actual scene preparation.</param>
    /// <param name="canvas">The borrowed WPF canvas.</param>
    /// <param name="driverType">The selected native device policy.</param>
    /// <param name="transportService">An optional controlled native transport boundary for headless tests.</param>
    internal D3D12WpfPresentation(
        Viewport3DX viewport,
        DPFCanvas canvas,
        SilkDriverType driverType = SilkDriverType.Hardware,
        Func<bool, bool>? transportService = null
    ) {
        this.viewport = viewport;
        this.canvas = canvas;
        this.driverType = driverType;
        this.transportService = transportService;
        canvas.ImageSource.ObservePublication = ObservePublication;
        demand = viewport.RenderDemand;
        invalidateScene2D = viewport.InvalidateRender;
        disposeViewport = FinishViewportDisposal;
        retireRemovedDevice = OnDeviceRemoval;
        queuedDeviceRemoval = OnQueuedDeviceRemoval;
        serviceTimer = new DispatcherTimer(DispatcherPriority.Background, canvas.Dispatcher) { Interval = TimeSpan.FromMilliseconds(16) };
        serviceTimer.Tick += ServiceSuspendedTransport;
        canvas.Rendering += OnRendering;
        canvas.PresentationChanged += OnPresentationChanged;
        canvas.ImageSource.FrontBufferChanged += OnFrontBufferChanged;
        demand.RequestRecovery();
    }

    /// <summary>Refreshes root notification ownership without allocating on an unchanged frame.</summary>
    /// <param name="roots">The actual viewport overlay roots.</param>
    internal void SetScene2DRoots(IList<SceneNode2D> roots) {
        var same = roots.Count == roots2D.Count;
        for (var index = 0; same && index < roots.Count; index++)
            same = ReferenceEquals(roots[index], roots2D[index]);
        if (same) return;
        foreach (var root in roots2D) root.RenderInvalidated -= invalidateScene2D;
        roots2D.Clear();
        for (var index = 0; index < roots.Count; index++) {
            var root = roots[index];
            roots2D.Add(root);
            root.RenderInvalidated += invalidateScene2D;
        }
    }

    /// <summary>Claims one GPU completion independently of copying, publishing, or empty draw counts.</summary>
    /// <returns>Whether a previously undelivered scene completion was claimed.</returns>
    internal bool TryTakeCompletedFrame() {
        if (notifiedCompletions == CompletedFrames) return false;
        notifiedCompletions++;
        return true;
    }

    /// <summary>Services transport before considering another demand-reserved scene frame.</summary>
    /// <param name="renderingTime">The WPF timestamp used by lightweight camera updates.</param>
    /// <param name="captureFrame">Whether this explicit caller requires a new captured scene.</param>
    /// <param name="waitForCompletion">Whether an explicit caller permits bounded native waits.</param>
    /// <param name="automaticFrame">Whether new submissions must respect the live automatic-rendering permission.</param>
    /// <returns>The actual scene draw count, or zero when idle, suspended, or transport-owned.</returns>
    internal int RenderFrame(
        TimeSpan renderingTime,
        bool captureFrame = false,
        bool waitForCompletion = false,
        bool automaticFrame = false
    ) {
        canvas.Dispatcher.VerifyAccess();
        if (IsDisposed || stopping) return 0;
        if (canvas.IsActive && !updating) viewport.PrepareHostFrameContracts();
        if (IsDisposed || stopping) return 0;
        if (updating) {
            demand.Request(D3D12RenderInvalidation.Render);
            return 0;
        }

        updating = true;
        var reserved = false;
        var accepted = false;
        var frameInvalidation = D3D12RenderInvalidation.None;
        try {
            _ = demand.TryTakeRecoveryRequest();
            DetectPresentationChanges();
            if (!ServiceTransport(waitForCompletion || captureFrame)) {
                if (CanRecordScene(automaticFrame))
                    viewport.UpdateWpfCamera(renderingTime);
                return 0;
            }

            viewport.RaiseCompletedWpfFrames(this);
            if (!CanRecordScene(automaticFrame)) return 0;
            if (bridge is null && !CreateNative()) return 0;
            if (captureFrame) demand.Request(D3D12RenderInvalidation.Render);
            reserved = demand.TryBeginFrame(out frameInvalidation);
            if (reserved) viewport.RaiseRendering();
            if (!CanRecordScene(automaticFrame)) return 0;
            viewport.UpdateWpfCamera(renderingTime);
            if (!CanRecordScene(automaticFrame)) return 0;
            if (!reserved) {
                if (!demand.TryBeginFrame(out frameInvalidation)) return 0;
                reserved = true;
                viewport.RaiseRendering();
                if (!CanRecordScene(automaticFrame)) return 0;
            }
            if (captureFrame) {
                LastCapturedFrame = null;
                CapturedSerial = 0;
            }

            var currentCommands = commands!;
            var target = bridge!.Target;
            currentCommands.Reset();
            recording = true;
            try {
                viewport.PublicationObservation.BeginFrame(Generation, SubmittedFrames + 1);
                var flight = viewport.FlightRecorder;
                var frameStarted = flight.IsRecording ? Stopwatch.GetTimestamp() : 0;
                flight.RecordEvent(Generation, SubmittedFrames + 1, "record.begin", presentationOwner: flightOwner);
                var draws = viewport.RecordWpfScene(renderer!, currentCommands, in target, canvas.EffectiveDpiScale);
                var recordMs = frameStarted == 0 ? 0 : Stopwatch.GetElapsedTime(frameStarted).TotalMilliseconds;
                flight.RecordEvent(Generation, SubmittedFrames + 1, "record.done", presentationOwner: flightOwner);
                lastFrameDraws = draws;
                if (device!.GetDeviceRemovedReason() < 0) {
                    recoveryBarrier ??= recoveryRegistration;
                    recoveryRegistration?.RequestRemoval();
                }

                if (!CanRecordScene(automaticFrame)) {
                    currentCommands.Close();
                    recording = false;
                    SetRecreationRequested("record-permission-lost");
                    return 0;
                }

                if (captureFrame) {
                    captureFootprint = device!.GetCopyableFootprint(target.ColorResource, out captureBytes);
                    captureReadback = device!.CreateBuffer(captureBytes, HeapType.Readback);
                    currentCommands.Transition(target.ColorResource, ResourceStates.CopySource);
                    currentCommands.CopyTextureToBuffer(captureReadback, target.ColorResource, in captureFootprint);
                }

                currentCommands.Transition(target.ColorResource, ResourceStates.Common);
                currentCommands.Close();
                recording = false;
                unfencedExecution = true;
                var submissionStarted = Stopwatch.GetTimestamp();
                ObservePublication("execute.begin");
                queue!.Execute(currentCommands);
                ObservePublication("execute.done");
                ObservePublication("signal.begin");
                pendingFence = queue!.Signal(fence!);
                flight.RecordEvent(Generation, SubmittedFrames + 1, "signal.done", presentationOwner: flightOwner);
                var submissionElapsed = Stopwatch.GetElapsedTime(submissionStarted);
                if (submissionElapsed.TotalMilliseconds >= 100 && (lastSubmissionLog == 0 ||
                    Stopwatch.GetElapsedTime(lastSubmissionLog).TotalSeconds >= 1)) {
                    lastSubmissionLog = Stopwatch.GetTimestamp();
                    LoggerLib.Logger.Warn("WPF queue submission fence {Fence} elapsedMs {ElapsedMs}",
                        pendingFence, submissionElapsed.TotalMilliseconds);
                }
                unfencedExecution = false;
                pendingFenceReported = false;
                pendingScene = true;
                stageStarted = Now();
                transportSerial = ++SubmittedFrames;
                if (frameStarted != 0)
                    flight.RecordFrame(Generation, transportSerial, frameStarted, (int) frameInvalidation,
                        renderer!.LastSceneUpdateMs, Math.Max(0, recordMs - renderer.LastSceneUpdateMs),
                        submissionElapsed.TotalMilliseconds, draws, flightOwner);
                ObserveSnapshot("submitted");
                copyStarted = false;
                accepted = true;
                if ((waitForCompletion || captureFrame) && !ServiceTransport(true) && recoveryBarrier is not null)
                    return 0;
                viewport.RaiseCompletedWpfFrames(this);
                return draws;
            } catch {
                SetRecreationRequested("record-failed");
                demand.RequestRecovery();
                if (recording) currentCommands.Close();
                throw;
            }
        } catch (System.Runtime.InteropServices.COMException) when (device is not null && device.GetDeviceRemovedReason() < 0) {
            recoveryBarrier ??= recoveryRegistration;
            recoveryRegistration?.RequestRemoval();
            demand.RequestRecovery();
            return 0;
        } catch (Exception error) {
            ObservePublication("render.error", error.HResult);
            SetRecreationRequested("render-failed");
            demand.RequestRecovery();
            throw;
        } finally {
            recording = false;
            if (reserved) demand.CompleteFrame(accepted);
            updating = false;
            if (recoveryRegistration is { IsRemovalRequested: true }) OnDeviceRemoval();
            UpdateServiceTimer();
            viewport.ScheduleManagerLifecycle();
            if (disposeRequested && deferredDisposal is null && !canvas.Dispatcher.HasShutdownStarted)
                deferredDisposal = canvas.Dispatcher.BeginInvoke(DispatcherPriority.Send, disposeViewport);
        }
    }

    /// <summary>Reads current scene eligibility again after application callbacks, preserving explicit-consumer permission.</summary>
    /// <param name="automaticFrame">Whether automatic rendering must still be enabled.</param>
    /// <returns>Whether a scene may be recorded or submitted at this boundary.</returns>
    private bool CanRecordScene(bool automaticFrame) =>
        !IsDisposed && !stopping && !recreateRequested &&
        recoveryRegistration is not { IsRemovalRequested: true } && viewport.OwnsWpfPresentation(this) &&
        viewport.CanSubmitNativeScene && viewport.CanRenderWpfScene && canvas.IsActive &&
        (!automaticFrame || viewport.WpfRenderingEnabled);

    /// <summary>Returns a new explicit capture, rejecting a publication-blocked request rather than returning stale pixels.</summary>
    /// <returns>The newly completed, normalized scene pixels.</returns>
    internal D3D12CapturedFrame CaptureFrame() {
        var requestedSerial = SubmittedFrames + 1;
        LastCapturedFrame = null;
        CapturedSerial = 0;
        _ = RenderFrame(TimeSpan.Zero, true, true);
        if (CapturedSerial != requestedSerial || LastCapturedFrame is not { } captured)
            throw new InvalidOperationException("The WPF transport is not available for a new captured scene.");
        return captured;
    }

    /// <summary>Coalesces dimensions, handle identity and effective DPI before native mutation.</summary>
    private void DetectPresentationChanges() {
        if (bridge is not null && canvas.NativeHandle != 0 &&
            (nativeHandle != canvas.NativeHandle || width != canvas.PixelWidth || height != canvas.PixelHeight))
            SetRecreationRequested("canvas-parameters");
        if (canvas.IsActive && dpiScale != canvas.EffectiveDpiScale) {
            dpiScale = canvas.EffectiveDpiScale;
            demand.Request(D3D12RenderInvalidation.SceneGraph);
        }
    }

    /// <summary>Advances each owned stage once, preserving the source and ready slot under backpressure.</summary>
    /// <param name="wait">Whether an explicit caller permits bounded GPU and query waits.</param>
    /// <returns>Whether transport is idle and scene recording may be considered.</returns>
    private bool ServiceTransport(bool wait) {
        if (transportService is not null) return transportService(wait);
        try {
            return ServiceTransportCore(wait);
        } catch (System.Runtime.InteropServices.COMException) when (device is not null && device.GetDeviceRemovedReason() < 0) {
            recoveryBarrier ??= recoveryRegistration;
            recoveryRegistration?.RequestRemoval();
            _ = TryRetireRemovedDevice();
            demand.RequestRecovery();
            return false;
        } catch (System.Runtime.InteropServices.COMException) when (bridge is { IsDeviceRemoved: true }) {
            // Only confirmed D3D11 removal permits retiring its failed query; live-device failures retain ownership.
            ObserveRecreationRequest("interop-device-removed");
            DrainSubmittedWorkForManagerDisposal();
            if (!TryDetach()) return false;
            ReleaseNative();
            recreateRequested = false;
            demand.Request(D3D12RenderInvalidation.SceneGraph);
            return canvas.IsActive && canvas.NativeHandle != 0;
        }
    }

    /// <summary>Advances normal transport while retaining all resources until completion or confirmed device removal.</summary>
    /// <param name="wait">Whether the caller permits bounded completion waits.</param>
    /// <returns>Whether a new scene may be recorded.</returns>
    private bool ServiceTransportCore(bool wait) {
        if (device is null) {
            if (recoveryBarrier is { CanRecreate: false }) {
                demand.RequestRecovery();
                return false;
            }

            recreateRequested = false;
            return canvas.IsActive && canvas.NativeHandle != 0 && canvas.PixelWidth != 0 && canvas.PixelHeight != 0;
        }

        if (recoveryRegistration is { IsRemovalRequested: true } || device.GetDeviceRemovedReason() < 0) {
            recoveryBarrier ??= recoveryRegistration;
            recoveryRegistration?.RequestRemoval();
            demand.RequestRecovery();
            _ = TryRetireRemovedDevice();
            return false;
        }

        if (unfencedExecution) {
            pendingFence = queue!.Signal(fence!);
            pendingScene = false;
            unfencedExecution = false;
            stageStarted = Now();
        }

        if (pendingFence != 0) {
            ObservePublication("fence.poll.begin");
            device.ThrowIfDeviceRemoved();
            var completedValue = fence!.CompletedValue;
            if (completedValue == ulong.MaxValue) {
                device.ThrowIfDeviceRemoved();
                throw new InvalidOperationException("The Direct3D 12 device stopped reporting valid frame completion.");
            }

            if (completedValue < pendingFence) {
                var elapsed = Now() - stageStarted;
                if (!pendingFenceReported && elapsed >= TimeSpan.FromSeconds(1)) {
                    pendingFenceReported = true;
                    LoggerLib.Logger.Warn(
                        "WPF GPU frame pending submitted {Submitted} completed {Completed} elapsedMs {ElapsedMs} deviceRemovedReason {DeviceRemovedReason}",
                        propertyValues: [pendingFence, completedValue, elapsed.TotalMilliseconds,
                            device.GetDeviceRemovedReason()]);
                }
                CheckDeadline();
                if (!wait) return false;
                var waitStarted = Stopwatch.GetTimestamp();
                ObservePublication("fence.wait.begin");
                fence.Wait(pendingFence, CompletionTimeout - (Now() - stageStarted));
                var waitElapsed = Stopwatch.GetElapsedTime(waitStarted);
                if (!pendingFenceReported && waitElapsed >= TimeSpan.FromSeconds(1)) {
                    pendingFenceReported = true;
                    LoggerLib.Logger.Warn("WPF explicit fence wait fence {Fence} elapsedMs {ElapsedMs}",
                        pendingFence, waitElapsed.TotalMilliseconds);
                }
                device.ThrowIfDeviceRemoved();
            }

            pendingFence = 0;
            var completedScene = pendingScene;
            if (pendingScene) {
                CompletedFrames++;
                ObservePublication("gpu.completed");
            }
            pendingScene = false;
            if (captureReadback is not null) {
                if (completedScene) {
                    LastCapturedFrame = D3D12PresentationSurface.CreateCapturedFrame(
                        captureReadback.Read(checked((int) captureBytes)), captureFootprint.Offset,
                        captureFootprint.Footprint.RowPitch, width, height, Format.FormatB8G8R8A8Unorm, true
                    );
                    CapturedSerial = transportSerial;
                }

                captureReadback.Dispose();
                captureReadback = null;
            }
        }

        viewport.RaiseCompletedWpfFrames(this);
        if (IsDisposed || stopping) return false;
        if (bridge!.IsCopyPending && !CompleteCopy()) return false;
        if (recreateRequested) {
            if (!TryDetach()) return false;
            ReleaseNative();
            recreateRequested = false;
            demand.Request(D3D12RenderInvalidation.SceneGraph);
            return canvas.IsActive && canvas.NativeHandle != 0;
        }

        if (transportSerial != 0 && !copyStarted) {
            if (!canvas.IsActive) {
                _ = TryDetach();
                return false;
            }
            viewport.PublicationObservation.Correlate(Generation, transportSerial);
            ObserveSnapshot("publish.begin");
            if (!canvas.ImageSource.TryBeginWrite()) {
                demand.RequestPublication();
                return false;
            }
            ObservePublication("copy.begin");
            try {
                bridge.BeginCopy(transportSerial, canvas.ImageSource);
            } catch {
                if (!bridge.IsCopyPending) canvas.ImageSource.EndWrite();
                throw;
            }
            copyStarted = true;
            CopiedFrames++;
            ObservePublication("copy.submitted");
            stageStarted = Now();
            if (!(SameTickPublication ? AwaitCopy() : CompleteCopy())) return false;
        }

        viewport.RaiseCompletedWpfFrames(this);
        if (IsDisposed || stopping) return false;
        if (!canvas.IsActive) {
            _ = TryDetach();
            return false;
        }

        if (bridge.HasReadySurface) {
            demand.RequestPublication();
            _ = demand.TryTakePublicationRequest();
            var surface = bridge.ReadySurface;
            var serial = bridge.ReadySerial;
            viewport.PublicationObservation.Correlate(Generation, serial);
            if (!canvas.ImageSource.IsWriteLocked) ObserveSnapshot("publish.begin");
            if (!canvas.ImageSource.TryPublish(surface, width, height)) {
                demand.RequestPublication();
                return false;
            }

            bridge.ConfirmPublication(serial);
            publishedSurface = surface;
            publishedSerial = serial;
            PublishedFrames++;
            ObserveSnapshot("published");
            viewport.PublicationObservation.Published();
            transportSerial = 0;
            copyStarted = false;
        } else if (demand.TryTakePublicationRequest() && publishedSurface != 0) {
            viewport.PublicationObservation.Correlate(Generation, publishedSerial);
            ObserveSnapshot("rebind.begin");
            if (!canvas.ImageSource.TryPublish(publishedSurface, width, height)) {
                demand.RequestPublication();
                return false;
            }

            bridge.ConfirmPublication(publishedSerial);
            ReboundFrames++;
            ObserveSnapshot("rebound");
        }

        return transportSerial == 0;
    }

    /// <summary>Polls D3D11 once, retaining the dispatcher write lease without a GPU wait or spin.</summary>
    /// <returns>Whether the copy stage has completed.</returns>
    private bool CompleteCopy() {
        ObservePublication("copy.poll.begin");
        if (!bridge!.IsCopyComplete) {
            CheckDeadline();
            return false;
        }

        ObservePublication("copy.ready");
        return true;
    }

    /// <summary>
    /// Polls a just submitted copy for at most <see cref="CopyWaitBudget"/> so that dirtying, unlock and the next scene
    /// follow in the same dispatcher callback; WPF then commits the image in this composition tick.
    /// </summary>
    /// <returns>Whether the copy completed; otherwise the retained write lease continues through later polls.</returns>
    /// <remarks>The D3D11 copy usually completes within 0.2 ms; an expired budget falls back to the next opportunity.</remarks>
    private bool AwaitCopy() {
        if (CompleteCopy()) return true;

        ObservePublication("copy.wait.begin");
        var spinner = new SpinWait();
        while (Now() - stageStarted < CopyWaitBudget) {
            // Never sleep: a one-millisecond sleep request can last a whole timer period.
            spinner.SpinOnce(sleep1Threshold: -1);
            if (!bridge!.IsCopyComplete) continue;
            ObservePublication("copy.ready");
            return true;
        }

        ObservePublication("copy.wait.expired");
        return false;
    }

    /// <summary>Rejects a stalled native stage without applying that timeout to WPF lock contention.</summary>
    private void CheckDeadline() {
        if (Now() - stageStarted >= CompletionTimeout)
            throw new TimeoutException("The WPF GPU or interop copy did not complete within five seconds.");
    }

    /// <summary>Finishes any native write before detaching and acknowledging the stable output as unbound.</summary>
    /// <returns>Whether detachment completed or no native allocation is bound.</returns>
    private bool TryDetach() {
        ObserveSnapshot("detach.request");
        if (!TryEndCopyWrite()) return false;
        if (!canvas.ImageSource.TryDetach()) {
            demand.RequestRecovery();
            return false;
        }

        bridge?.ConfirmDetached();
        if (publishedSurface != 0) demand.RequestPublication();
        return true;
    }

    /// <summary>Releases a retained image lease only after copy completion or confirmed D3D11 removal.</summary>
    /// <returns>False while live-device copy work still owns the image; callers must retain and retry.</returns>
    private bool TryEndCopyWrite() {
        if (bridge is { IsCopyPending: true } && !bridge.IsDeviceRemoved) {
            try {
                if (!bridge.IsCopyComplete) return false;
            } catch (TimeoutException) {
                return false;
            } catch (System.Runtime.InteropServices.COMException) when (bridge.IsDeviceRemoved) {
                // Confirmed removal, unlike timeout, retires the outstanding native write.
            }
        }
        canvas.ImageSource.EndWrite();
        return true;
    }

    /// <summary>Creates one complete submission/recording lifetime over the bridge's canonical target.</summary>
    /// <returns>Whether a complete live generation was created.</returns>
    private bool CreateNative() {
        if (recoveryBarrier is { CanRecreate: false }) {
            demand.RequestRecovery();
            return false;
        }

        nativeHandle = canvas.NativeHandle;
        width = canvas.PixelWidth;
        height = canvas.PixelHeight;
        if (nativeHandle == 0 || width == 0 || height == 0)
            throw new InvalidOperationException("The canvas has no native presentation size.");
        try {
            var selectedDriver = viewport.EffectsManager?.EnableSoftwareRendering == true
                ? SilkDriverType.Warp
                : driverType;
            device = SilkD3D12DeviceFactory.CreateForAdapter(
                viewport.EffectsManager?.AdapterIndex ?? -1,
                driverType: selectedDriver
            );
            recoveryRegistration = new D3D12PresentationDeviceRecovery(
                device.NativePointer, canvas.Dispatcher, retireRemovedDevice, queuedDeviceRemoval
            );
            if (device.GetDeviceRemovedReason() < 0) {
                recoveryBarrier = recoveryRegistration;
                recoveryRegistration.RequestRemoval();
                _ = TryRetireRemovedDevice();
                return false;
            }

            queue = device.CreateCommandQueue();
            commands = device.CreateCommandContext();
            fence = device.CreateFence();
            bridge = new D3D12ImageInteropBridge(device, nativeHandle, width, height);
            renderer = new D3D12FrameRenderer(
                device, Format.FormatB8G8R8A8Unorm, viewport.EffectsManager,
                D3D12ColorOutputMode.Premultiplied
            );
            Generation++;
            recoveryBarrier = null;
            viewport.MarkPresentationInitialized();
            return true;
        } catch (System.Runtime.InteropServices.COMException exception) when (device is null &&
                                                                              D3D12PresentationDeviceRecovery.IsRemovalFailure(exception)) {
            D3D12PresentationDeviceRecovery.ProbeForRemoval();
            demand.RequestRecovery();
            return false;
        } catch (System.Runtime.InteropServices.COMException) when (device is not null && device.GetDeviceRemovedReason() < 0) {
            recoveryBarrier ??= recoveryRegistration;
            recoveryRegistration?.RequestRemoval();
            _ = TryRetireRemovedDevice();
            demand.RequestRecovery();
            return false;
        } catch {
            ReleaseNative();
            throw;
        }
    }

    /// <summary>Reports queued retirement failures while retaining failed native ownership for a controlled retry.</summary>
    private void OnQueuedDeviceRemoval() {
        try {
            OnDeviceRemoval();
        } catch (Exception exception) {
            ReportAutomaticRenderFailure(exception);
        }
    }

    /// <summary>Reports an automatic failure and contains a second teardown failure without losing native ownership.</summary>
    /// <param name="exception">The failure from an automatic frame, transport tick, or queued recovery.</param>
    internal void ReportAutomaticRenderFailure(Exception exception) {
        ObservePublication("automatic.error", exception.HResult);
        LoggerLib.Logger.Error(exception,
            "WPF automatic render failed submitted {Submitted} completed {Completed} deviceRemovedReason {DeviceRemovedReason}",
            propertyValues: [pendingFence, fence is { IsDisposed: false } ? (object)fence.CompletedValue : "unavailable",
                device is { IsDisposed: false } ? (object)device.GetDeviceRemovedReason() : "unavailable"]);
        viewport.StopRendering();
        try {
            viewport.HandleRenderException(canvas, new RelayExceptionEventArgs(exception));
        } catch (Exception retryException) {
            serviceTimer.Stop();
            LoggerLib.Logger.Error(retryException, "WPF recovery teardown failed; native resources remain owned for retry");
            viewport.SetCurrentValue(Viewport3DX.RenderExceptionProperty, retryException);
            demand.RequestRecovery();
        }
    }

    /// <summary>Confirms requested discovery and retains removal until CPU callbacks release this generation.</summary>
    private void OnDeviceRemoval() {
        canvas.Dispatcher.VerifyAccess();
        if (IsDisposed || device is null || recoveryRegistration is null) return;
        if (!recoveryRegistration.IsRemovalRequested) {
            if (device.GetDeviceRemovedReason() >= 0) return;
            recoveryBarrier ??= recoveryRegistration;
            recoveryRegistration.RequestRemoval();
            return;
        }

        recoveryBarrier ??= recoveryRegistration;
        SetRecreationRequested("device-removed");
        demand.RequestRecovery();
        try {
            if (!updating && !stopping) {
                updating = true;
                try {
                    _ = TryRetireRemovedDevice();
                } finally {
                    updating = false;
                }
            }
        } finally {
            UpdateServiceTimer();
        }
    }

    /// <summary>Releases a removed generation only after actual copy completion and actual WPF detachment.</summary>
    /// <returns>Whether this owner has released every native reference.</returns>
    private bool TryRetireRemovedDevice() {
        if (recording) return false;
        if (bridge is { IsCopyPending: true }) {
            try {
                if (!bridge.IsCopyComplete) return false;
            } catch (TimeoutException) {
                // A live D3D11 copy still owns the bridge; retain it and poll through the recovery timer.
                return false;
            } catch (System.Runtime.InteropServices.COMException) when (bridge.IsDeviceRemoved) {
                // Only confirmed D3D11 removal permits abandoning its query.
            }
        }

        if (!TryDetach()) return false;
        ReleaseNative();
        LastCapturedFrame = null;
        CapturedSerial = 0;
        recreateRequested = false;
        demand.Request(D3D12RenderInvalidation.SceneGraph);
        demand.RequestRecovery();
        return true;
    }

    /// <summary>Releases a quiescent and detached generation without disposing application-owned objects.</summary>
    private void ReleaseNative() {
        if (device is not null && device.GetDeviceRemovedReason() < 0) {
            recoveryBarrier ??= recoveryRegistration;
            recoveryRegistration?.RequestRemoval();
        }

        captureReadback?.Dispose();
        captureReadback = null;
        renderer?.Dispose();
        renderer = null;
        bridge?.Dispose();
        bridge = null;
        commands?.Dispose();
        commands = null;
        fence?.Dispose();
        fence = null;
        queue?.Dispose();
        queue = null;
        device?.Dispose();
        device = null;
        recoveryRegistration?.Unregister();
        recoveryRegistration = null;
        pendingFence = transportSerial = publishedSerial = 0;
        publishedSurface = 0;
        copyStarted = pendingScene = unfencedExecution = false;
    }

    /// <summary>Drains and detaches before the viewport begins irreversible application-scene disposal.</summary>
    internal void PrepareForDisposal() {
        BeginDisposalPreparation();
        if (!TryFinishDisposalPreparation())
            throw new TimeoutException("The WPF image is still bound; native resources remain owned for disposal retry.");
    }

    /// <summary>Gets the existing finite completion budget for dispatcher-yielding detach attempts.</summary>
    internal static TimeSpan DisposalTimeout => CompletionTimeout;

    /// <summary>Stops new submissions and drains D3D12 before any image or native resource is released.</summary>
    internal void BeginDisposalPreparation() {
        canvas.Dispatcher.VerifyAccess();
        if (IsDisposed || disposalPrepared) return;
        stopping = true;
        serviceTimer.Stop();
        if (device is not null) {
            if (device.GetDeviceRemovedReason() < 0) {
                recoveryBarrier ??= recoveryRegistration;
                recoveryRegistration?.RequestRemoval();
            }

            if (device.Handle->GetDeviceRemovedReason() >= 0) {
                var drain = queue!.Signal(fence!);
                fence!.Wait(drain, CompletionTimeout);
            }

            pendingFence = 0;
            unfencedExecution = false;
        }
    }

    /// <summary>Finalizes the image before acknowledging detachment and draining the retained D3D11 bridge.</summary>
    /// <returns>False only for an image-lock miss; native and unexpected failures propagate.</returns>
    internal bool TryFinishDisposalPreparation() {
        canvas.Dispatcher.VerifyAccess();
        if (IsDisposed || disposalPrepared) return true;
        if (!TryEndCopyWrite()) return false;
        if (!canvas.ImageSource.TryDispose()) {
            demand.RequestRecovery();
            return false;
        }
        bridge?.ConfirmDetached();
        if (publishedSurface != 0) demand.RequestPublication();
        bridge?.Dispose();
        bridge = null;
        disposalPrepared = true;
        return true;
    }

    /// <summary>Defers viewport/application disposal until a reentrant scene-recording request has unwound.</summary>
    /// <returns>Whether final disposal must be deferred.</returns>
    internal bool DeferViewportDisposalIfRecording() {
        if (!recording) return false;
        stopping = disposeRequested = true;
        return true;
    }

    /// <summary>Completes the retained disposal request after no node hook can access borrowed commands.</summary>
    private void FinishViewportDisposal() {
        deferredDisposal = null;
        viewport.FinishWpfViewportDisposalAsync(this);
    }

    /// <summary>Completes bounded native teardown; a failed detach/drain retains the owner for explicit retry.</summary>
    public void Dispose() {
        if (IsDisposed) return;
        if (DeferViewportDisposalIfRecording()) return;
        PrepareForDisposal();
        deferredDisposal?.Abort();
        deferredDisposal = null;
        disposeRequested = false;
        serviceTimer.Stop();
        serviceTimer.Tick -= ServiceSuspendedTransport;
        canvas.Rendering -= OnRendering;
        canvas.PresentationChanged -= OnPresentationChanged;
        canvas.ImageSource.FrontBufferChanged -= OnFrontBufferChanged;
        canvas.ImageSource.ObservePublication = null;
        foreach (var root in roots2D) root.RenderInvalidated -= invalidateScene2D;
        roots2D.Clear();
        ReleaseNative();
        IsDisposed = true;
    }

    /// <summary>Forwards each automatic timestamp once through the same productive frame consumer.</summary>
    /// <param name="sender">The canvas forwarding the original WPF tick.</param>
    /// <param name="args">The original WPF frame timestamp.</param>
    private void OnRendering(object? sender, RenderingEventArgs args) {
        if (IsDisposed || stopping ||
            (hasRenderingTime && args.RenderingTime == lastRenderingTime)) return;
        hasRenderingTime = true;
        lastRenderingTime = args.RenderingTime;
        try {
            _ = RenderFrame(args.RenderingTime, automaticFrame: true);
        } catch (Exception exception) {
            ReportAutomaticRenderFailure(exception);
        }
    }

    /// <summary>Requests lifecycle work without invalidating an otherwise unchanged scene.</summary>
    /// <param name="sender">The changed canvas.</param>
    /// <param name="args">The retained lifecycle notification.</param>
    private void OnPresentationChanged(object? sender, EventArgs args) {
        if (IsDisposed || stopping) return;
        hasRenderingTime = false;
        demand.RequestRecovery();
        if (publishedSurface != 0) demand.RequestPublication();
        UpdateServiceTimer();
    }

    /// <summary>Requests retained-image rebinding independently of the scene budget.</summary>
    /// <param name="sender">The changed D3DImage owner.</param>
    /// <param name="args">The frontbuffer notification.</param>
    private void OnFrontBufferChanged(object? sender, EventArgs args) {
        ObserveSnapshot("frontbuffer.changed");
        if (IsDisposed || stopping) return;
        demand.RequestRecovery();
        if (publishedSurface != 0) demand.RequestPublication();
    }

    /// <summary>Retries pending transport independently of composition and retains inactive retirement service.</summary>
    private void UpdateServiceTimer() {
        if (!IsDisposed && !stopping && !updating && !viewport.IsDisposed && viewport.OwnsWpfPresentation(this) &&
            (recoveryRegistration is { IsRemovalRequested: true } || (canvas.IsActive && HasPendingTransport) ||
             (!canvas.IsActive &&
              (pendingFence != 0 || unfencedExecution || bridge is { IsCopyPending: true } ||
               canvas.ImageSource.BoundSurface != 0))))
            serviceTimer.Start();
        else serviceTimer.Stop();
    }

    /// <summary>Advances active transport only; inactive canvases retain the normal retirement path.</summary>
    /// <param name="sender">The bounded retirement timer.</param>
    /// <param name="args">The retained timer event arguments.</param>
    private void ServiceSuspendedTransport(object? sender, EventArgs args) {
        canvas.Dispatcher.VerifyAccess();
        if (IsDisposed || stopping || updating || viewport.IsDisposed || !viewport.OwnsWpfPresentation(this)) {
            UpdateServiceTimer();
            return;
        }
        try {
            if (!canvas.IsActive) {
                _ = RenderFrame(TimeSpan.Zero, automaticFrame: true);
                return;
            }

            updating = true;
            try {
                _ = demand.TryTakeRecoveryRequest();
                DetectPresentationChanges();
                _ = ServiceTransport(false);
            } finally {
                updating = false;
                if (recoveryRegistration is { IsRemovalRequested: true }) OnDeviceRemoval();
                UpdateServiceTimer();
                viewport.ScheduleManagerLifecycle();
            }
        } catch (Exception exception) {
            serviceTimer.Stop();
            ReportAutomaticRenderFailure(exception);
        }
    }

    /// <summary>Forwards call boundaries to the viewport's finite observation, never to render demand.</summary>
    private void ObservePublication(string phase, int status = 0) {
        viewport.FlightRecorder.RecordEvent(Generation, viewport.PublicationObservation.Frame,
            phase, status, presentationOwner: flightOwner);
        var observation = viewport.PublicationObservation;
        if (!observation.IsActive) return;
        if (transportSerial != 0) observation.Correlate(Generation, transportSerial);
        observation.Record(phase, status);
    }

    /// <summary>Samples existing counters and slot identities only at publication milestones.</summary>
    private void ObserveSnapshot(string phase) {
        if (viewport.FlightRecorder.IsRecording) {
            var state = new FlightPublicationState(SubmittedFrames, CompletedFrames, CopiedFrames,
                PublishedFrames, ReboundFrames, bridge?.ReadySerial ?? 0,
                bridge?.SurfaceSlot(bridge.ReadySurface) ?? -1, publishedSerial,
                bridge?.SurfaceSlot(canvas.ImageSource.BoundSurface) ?? -1, canvas.ImageSource.IsFrontBufferAvailable);
            viewport.FlightRecorder.RecordEvent(Generation, viewport.PublicationObservation.Frame,
                phase, publication: state, presentationOwner: flightOwner);
        }
        var observation = viewport.PublicationObservation;
        if (!observation.Record(phase, write: false)) return;
        var meshes = renderer?.FrameMeshes ?? default;
        LoggerLib.Logger.Info("WPF publication state owner {Owner} generation {Generation} frame {Frame} phase {Phase} submitted {Submitted} completed {Completed} copied {Copied} published {Published} rebound {Rebound} sceneDraws {SceneDraws} preparedMeshes {PreparedMeshes} meshPassCandidates {MeshCandidates} meshPassDraws {MeshDraws} readySerial {ReadySerial} readySlot {ReadySlot} boundSerial {BoundSerial} boundSlot {BoundSlot} frontBuffer {FrontBuffer}",
            propertyValues: [observation.Owner, Generation, observation.Frame, phase, SubmittedFrames, CompletedFrames,
            CopiedFrames, PublishedFrames, ReboundFrames, lastFrameDraws, renderer?.PreparedMeshes ?? 0, meshes.Candidates, meshes.Draws,
            bridge?.ReadySerial ?? 0, bridge?.SurfaceSlot(bridge.ReadySurface) ?? -1,
            publishedSerial, bridge?.SurfaceSlot(canvas.ImageSource.BoundSurface) ?? -1, canvas.ImageSource.IsFrontBufferAvailable]);
    }

    /// <summary>Reads monotonic time without allocating a stopwatch.</summary>
    /// <returns>The current native-stage timestamp.</returns>
    private static TimeSpan Now() => Stopwatch.GetElapsedTime(0);
}
