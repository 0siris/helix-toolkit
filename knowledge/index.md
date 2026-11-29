---
okf_version: "0.2"
---

# Helix Toolkit Knowledge Bundle

* [SourceLink security servicing](build.md#requirements) - SourceLink.GitHub 10.0.403 restores
  the corrected Git build task while preserving private build assets and renderer behavior.

* [Stable WPF output surface](projects/silktoolkit.md#stable-output-surface-per-wpf-generation) - One output
  per generation, dispatcher write lease across nonwaiting copy polls, exact query completion and retryable
  teardown and post-decrement Unlock retry; shipped .NET 11 lock accounting is separate from native MIL/RDP visibility and performance.

* [Same-tick copy completion](projects/silktoolkit.md#same-tick-copy-completion) - A copy awaited for at most
  2 ms publishes in the callback that submitted it, one image per WPF tick instead of two; AppContext switch to disable.

* [Composition-independent accepted transport](projects/silktoolkit.md#composition-independent-accepted-transport-service) -
  Existing Background timer for active pending transport, guarded nonwaiting service and idle shutdown;
  real subscription tests use a controlled native boundary and do not establish MIL/RDP pixels.

* [User-controlled render flight recorder](projects/silktoolkit.md#bounded-user-controlled-render-flight-recorder) -
  Fixed opt-in value buffers, existing transport/counter correlation, CPU-only sections and explicit GPU/MIL limits.

* [Read-only renderer diagnostics](projects/silktoolkit.md#read-only-renderer-diagnostics) - Existing-device
  LUID and matching DXGI metadata, separate presentation/interop observations and explicit unknown state.

* [Surface-curve rasterizer bias](projects/silkcore.md#surface-curve-rasterizer-bias) - Per-geometry rasterizer
  forwarding, dynamic cached PSOs and small verified software-WARP occlusion regressions.

* [Stable COM outputs in D3DImage interop](projects/silktoolkit.md#stable-com-outputs-in-d3dimage-interop) -
  Stack or pinned native outputs, cleared ownership and nine headless GC/failure/enumeration cases;
  hardware presentation and already published consumer binaries remain separate.

## Repository

The [coding policy](/policies/csharp-coding-conventions.md#assertions) fixes ValidSphere at `1.0.0`, shared
with MeshMeister consumers; this package pin changes no renderer behavior.

* [Repository](/repository.md) - Current repository purpose, layout, and source references.
* [Build](/build.md) - SDK, shell, solution, and build commands.
* [Project Source Knowledge Graph](/graphify-database.md) - Generated Graphify database for C# and MSBuild source relationships.
* [CSharp Coding Conventions](/policies/csharp-coding-conventions.md) - Phased C#/.NET style, Logging, Assertions, testing, and compatibility policy.

## Architecture

* [Current Solution](/architecture/current-solution.md) - `Source/SilkToolkit.slnx` and the main project graph.
* [WPF Composition Contracts](/architecture/wpf-composition-contracts.md) - P3.0 ownership, transport, pixels, recovery and parallel integration boundaries.

## Projects

* [Diffuse helper normals](/projects/silkcore.md#diffuse-helper-meshes-without-normals) - Measured original FXC intensity
  for helper geometry without normals, shared by ordinary and transparent passes.

* [SilkCore](/projects/silkcore.md) - Core renderer, update/maintenance/visibility ordering, pre-pick octree preparation,
  GPU-only intersection attachment, paged selection-effect descriptors, native mesh-intersection compute/indirect
  drawing, mesh material facing/culling, fence-safe resource cleanup and reference-counted pool entry ownership.
* [SilkToolkit](/projects/silktoolkit.md) - Windows/WPF-facing toolkit, hidden native camera-input regressions,
  nonblocking frame completion, safe native lifetimes and restored original public CLR/XAML namespaces.

* [SilkToolkit](/projects/silktoolkit.md) - Windows/WPF-facing toolkit built on SilkCore.
  Its pre-frame callback and public pointer/readiness observations support deferred application input
  without turning post-presentation notifications into a scheduling guarantee.
  Native path strokes use the existing Scene2D/Sprite2D transport; a thin noninteractive path wrapper and
  read-only actual presentation metrics retain their separate geometry, layout and input responsibilities.
* [SilkAssimp](/projects/silkassimp.md) - Assimp-based model loading, transformed child export and mesh-index ownership.
* [ShaderBuilder](/projects/shaderbuilder.md) - HLSL shader build support, include/compiler/metadata invalidation,
  strict 125-resource packaging and the dedicated explicit-frame Meshmixer PHONG pair.

## Testing

* [Silk Test Strategy](/testing/silk-tests.md) - xUnit v3 projects, categories, local commands, and non-blocking coverage reporting.
* [WPF Composition Phase 4](/testing/wpf-composition-phase4.md) - Public presentation integration, original-contract reviews and serial acceptance evidence.
* [WPF Composition Phase 5](/testing/wpf-composition-phase5.md) - Rendering/lifetime audits, actual backend measurements and recovery qualification limits.

## Backlog

* [D3D12 WPF Composition](/backlog/d3d12-wpf-composition.md) - Phased demand-driven composition plan and isolated GPU interoperability proof.

* [D3D12-WPF-Komposition](/backlog/d3d12-wpf-composition-plan.md) - Eigenständig übergebbarer Plan für einen
  D3DImage-Präsentationspfad; historischer Übergabeplan, durch die implementierte WPF-Komposition abgelöst.
* [DX12 Migration Plan](/backlog/dx12-migration-plan.md) - Resumable phased Direct3D12 and DXC cutover plan.
* [AddTube Reimplementation](/backlog/addtube-reimplementation.md) - Port of upstream #2251 to Silk.NET math.
* [WPF Swap-Chain Canvas Plan](/backlog/wpf-swapchain-canvas-plan.md) - Rein WPF basierte IRenderCanvas-Implementierung als schaltbare Alternative zur WinForms-basierten Variante.

## References

* [OKF Specification](/references/okf-spec.md) - Local OKF v0.2 specification used for this bundle.


SilkAssimp knowledge records actual primitive-face conversion, internal/external context ownership, temporary
animation cleanup and independent PBR/texture-path fallback behavior, preserving child placement and mesh indices.

SilkAssimp now also records independent animation channels and the restored source export timebase; SilkCore records periodic noise, final-field normalization and permutation publication.

Toolkit input ownership now retains ordinary WPF mouse callbacks across the native child boundary; build
knowledge records explicit same-version CodeDom/CSharp package restoration instead of cache-only HintPaths.

SilkCore records source-faithful two-key overwrite/lookup and corrected association equality, with additive pair
carriers preserving established tuple enumeration and removal signatures.

SilkCore also records paged ordinary/peeling descriptors, headless capacity/lifecycle regressions and opt-in PIX instrumentation.

SilkAssimp records the SharpAssimp 6.0.12 upgrade with preserved animation/material ownership fixes;
remote wireframe additions coexist with current profiling, completed-fence and empty-scene SSAO behavior.

SilkCore records bounded attached-2D invalidation and repaint propagation after the visible Desktop startup fix.

SilkCore and SilkToolkit record the restored original host boundary backed by the actual native frame, retained
fence-safe context and original/current WPF property bindings.

The project concepts also cover application-owned native buffer serialization and original material pass selection.

SilkToolkit also owns the shared bounded WPF viewport-widget overlay, retaining its historical public namespace.

Current native-child [button observations](/projects/silktoolkit.md#current-buttons-across-the-native-child-boundary)
retain ordinary WPF fallback and disposal semantics while leaving application ownership guards authoritative.

SilkCore also records fence-reusable collision publications, separate active counts and capacity, and
safe whole-generation replacement boundaries in [SilkCore](/projects/silkcore.md#fence-reusable-collision-publications).

[Empty annotation lines](/projects/silkcore.md#empty-annotation-lines) documents zero-segment D3D12
preparation and validation of actual endpoint indices, covered without native devices.

SilkCore also records the checked native collision dispatch dimensions and append-capacity bound in
[SilkCore](/projects/silkcore.md#collision-dispatch-dimensions-and-output-bound).

[Billboard resources](projects/billboard-resources.md): prepare the current geometry before texture
binding, write null t0 for missing textures and clear registered descriptors before releasing registrations.
CPU/source contracts do not establish native glyph rendering or application freeze recovery.

[Collision diagnostics](projects/silkcore.md#bounded-collision-diagnostics-and-rejected-publications):
bounded workload/fence events and oversized publication rejection without automatic render failure.

[TopMost overlay boundaries](projects/silktoolkit.md#topmost-overlay-boundaries): inherited overlay
classification, depth-only reset and main-camera/viewport restoration, with isolated offscreen WARP glyph checks.


* [Empty native mesh lifecycle](/projects/silkcore.md#empty-native-mesh-lifecycle) - Existing geometry eligibility,
  first-index buffer recovery and measured WARP coverage, with the remaining broad-test failures qualified.


The SilkToolkit project records the actual WPF/ HWND pre-frame callback, passive allocation metrics
and existing-guard disposal protection. New18 cases yield16 passes plus two unchanged WPF warm
transport failures; this bounded result does not qualify all interop, reload or physical input behavior.

The [test strategy](/testing/silk-tests.md#camera-and-selection-line-fixture-namespace-recovery-2026-10-25)
records a namespace-only recovery of two existing fixtures: complete Core test-project compilation and
20 actual camera/line passes, with previous broad failures and WPF policy limits retained.


The [renderer test contracts](/testing/silk-tests.md#renderer-test-contracts-2026-10-25)
separate randomized SSAO structure from equality and cache retirement from disposal.
Three focused cases pass in both configurations; Debug624 passes while four separate
Release intersection allocation assertions remain open. Independent review has no findings for the three fixes;
no product source changed.


[Measured intersection allocation baseline](/testing/silk-tests.md#measured-intersection-allocation-baseline-2026-10-25)
retains exact differential allocation and real warm-pixel proof: Debug/Release each624/624.
The four fixed-positive-byte failures are resolved without a product change; independent
review has no findings. WPF policy and complete application acceptance remain separate.

[Approved WPF software publication](/architecture/wpf-composition-contracts.md#approved-software-publication-while-hardware-frontbuffer-is-unavailable-2026-10-25)
removes four hardware-availability vetoes while retaining slot/lock/device-loss protection. Debug/Release
9 policy cases and 47 existing owner cases pass; independent SOURCE/DATA review has no confirmed P1/P2/P3.
Synchronous diagnostic pixels do not establish asynchronous MIL freshness or standalone acceptance.


[Awaitable WPF teardown](/architecture/wpf-composition-contracts.md#awaitable-wpf-teardown-before-application-ownership-ends-2026-10-25)
connects the existing explicit and recording-deferred owners to bounded image-detach preparation.
R1 preserves its observed46/47 failure; R2 passes owner47/47 and policy9/9 in both configurations.
The real application repair/history/save-reopen/close path passes. R3 also retains derived application
nodes before preparation; two new D/R regressions and actual Closed disposal pass, independent review
has no new P1/P2/P3. Full asynchronous-MIL/product acceptance remains open.


* [Shared post-scene regions](architecture/wpf-composition-contracts.md#shared-post-scene-inspector-regions-2026-10-25) - Existing frame/depth/shader owners, native-width caller transport and D/R render checks; intermittent lock-pressure and physical-input evidence remain open.


Actual Inspector review found application helper faces still select ordinary LEQUAL instead of native LESS.
See the [correction boundary](architecture/wpf-composition-contracts.md#actual-review-correction-inspector-helper-faces-2026-10-25); no source/product closure.


The application [strict helper-face correction](architecture/wpf-composition-contracts.md#application-helper-face-strict-depth-correction-2026-10-25)
passes two D/R red-to-green regressions while ordinary diffuse and library code remain unchanged. Final R2 report pending.


The final independent application helper-face R2 review is complete without new source/data-integrity findings;
open lock-pressure, cursor cleanup and full-product limits remain separate.


WPF lock-pressure knowledge now separates accepted scene submission from a retained-publication lock
miss. One test file preserves all original checks and adds a real retained-demand regression; D/R two
direct and ten policy cases pass. Product code is unchanged; the independent final review is complete without new confirmed findings.

* [Invalidated curve frame evidence](projects/silktoolkit.md#invalidated-curve-frames-and-the-offscreen-evidence-boundary) -
  Three actual public invalidation paths, sixty completed windowless WARP frames with full mesh
  interior coverage, and the separate unmeasured WPF publication boundary.

* [Bounded publication observation](projects/silktoolkit.md#bounded-input-triggered-publication-observation) — One input-triggered window with fixed budgets, real owner counters and managed publication/MIL evidence boundaries.
