# Knowledge Bundle Update Log

## 2026-12-12 Generated shader manifest

* Git ignores the [ShaderBuilder](/projects/shaderbuilder.md) manifest on Linux and Windows.

## 2026-12-11 .NET 11 build toolchain

* Use the .NET 11 SDK in local builds and CI. The Windows projects and the portable logger target .NET 11.
* See [Build environment](/build.md#requirements).

## 2026-12-01 — Shared collision owners compared once per change

* `GeometryBufferModel.ContentVersion` counts geometry replacements and non-bounds change notifications;
  `IntersectionMeshSnapshot.CanShare` repeats its complete comparison only after a new version, not before every frame.
* See [Shared collision owners compared once per change](/projects/silkcore.md#shared-collision-owners-compared-once-per-change).

## 2026-11-29 — Same-tick copy completion

* Await a just submitted D3D11 copy for at most 2 ms so that dirty, unlock and the next scene follow in the same
  dispatcher callback; AppContext switch `SilkToolkit.Wpf.DisableSameTickPublication` restores one poll per tick.
* See [Same-tick copy completion](/projects/silktoolkit.md#same-tick-copy-completion).

## 2026-11-29 — Partial mesh buffer updates

* Add `UpdateVertices`, `UpdateColors` and `UpdateTriangles` overloads with element indices and
  `GeometryElementsChangedEventArgs`; the D3D12 resource manager writes only the named elements.
* Bounds and octree changes no longer rewrite mesh buffers.
* Align the ValidSphere test reference of SilkCore.Tests and CrossSectionDemo with 1.0.0 so the solution restores.
* See [Partial mesh buffer updates](/projects/silkcore.md#partial-mesh-buffer-updates).

## 2026-11-06 — Align consumer dependency versions

* Align ValidSphere 1.0.0, SourceLink.GitHub 10.0.403 and System.CodeDom 10.0.14 with the consuming solution.
* Service the native DXC compiler to 1.9.2609.5, preserving shader sources, techniques and buffer contracts.
* Align the nested LoggerLib Serilog reference to 4.4.0 without changing logging APIs or sinks.
* Update the current build/assertion documentation; historical validation records retain their original versions.

## 2026-11-06 — Service the SourceLink Git build task

* Update the existing private SourceLink.GitHub reference from 10.0.301 to 10.0.303, restoring the corrected
  Microsoft.Build.Tasks.Git 10.0.303 package for GHSA-23fw-v26w-5fgq.
* Preserve runtime dependencies, public renderer APIs and existing asset visibility.
* Record the build dependency and link it from the knowledge index; consumer validation stays in the parent solution.

## 2026-11-03 — Retain one stable WPF output per presentation generation

* Replace normal-frame destination rotation with a successful WPF write lease before the existing D3D11 copy.
* Retain that dispatcher lease across nonwaiting polls; dirty/unlock only after query completion, retaining
  live-copy resources on timeout/failure and draining before detach/disposal or confirmed device retirement.
* Preserve schema 1 with actual lock/copy/publication phases and document the changed publish-begin ordering.
* Record CPU COM/state/timer regressions and the actual shipped .NET 11 RC3 lock contract; keep native pixels,
  asynchronous MIL continuity, legitimate recreation and desktop performance outside the headless evidence.

## 2026-11-03 — Service active accepted transport independently of composition

* Extend the existing 16-ms Background timer to active pending transport without scene reservation or camera work.
* Preserve inactive retirement, owner/updating/stop/removal guards, last-image retention and native publication rules.
* Record actual dispatcher-subscription regressions with controlled native service and separate native/MIL limits.

## 2026-11-03 — Bounded user-controlled render flight recorder

* Add disabled-by-default fixed frame/event buffers with nonblocking append, retained stopped data and explicit clear.
* Reuse productive WPF publication callbacks and native serial/generation, adding presentation-owner identity and monotonic time.
* Measure existing scene preparation/record/submission CPU sections only while enabled; never create queries, waits, devices or demand.
* Keep one-shot observation/log budgets intact and separate fence latency from unknown GPU execution/MIL output.
* Verify capacity/drops/lifecycle/expiry/correlation and productive image callback without windows or devices; regenerate source graph.

## 2026-11-03 — Read actual presentation device diagnostics

* Add dispatcher-bound `Viewport3DX.GetRenderDiagnostics` without device creation, render submission or probes.
* Resolve the existing device's LUID through DXGI, retaining unknown metadata rather than inventing an adapter.
* Keep presentation, bridge LUID and front-buffer availability separate from WPF/MIL acceleration claims.
* Verify the lookup with an explicit software-WARP device and a missing-device case, without windows or frames.

## 2026-11-03 — Restore surface-curve rasterizer bias

* Forward existing geometry rasterizers through ordinary material-pass resolution, including line, point and
  billboard cores; retain mesh, native depth testing and both existing complete rasterizer cache keys.
* Document dynamic PSO selection and bounded 32 by 32 verified software-WARP ribbon/foreground checks with
  original consumer bias pairs, plus the separate physical-GPU and live-application acceptance boundaries.

## 2026-11-03 — Stabilize D3DImage COM output ownership

* Document the unpinned Silk.NET 2.23.0 generic output into movable managed owners; use stack D3D9Ex
  creation and pinned adjacent field/array outputs without changing native ABI or adapter policy.
* Clear real owners before Release and preserve borrowed-device, detach and GPU-quiescence boundaries.
* Nine headless cases cover legacy address movement, creation/failure references, both real owners'
  fake-COM adapter enumeration and repeated partial cleanup. No hardware or visible acceptance claimed.

## 2026-10-25 — Prepare explicit and deferred WPF teardown before scene release

* Add bounded dispatcher-owned preparation using the existing image/presentation owners; preserve zero-time lock, balanced Unlock, fence/query and device-loss guards, with no new timer or scheduler.
* Preserve the real Release-Cancel lockmiss and R1 owner46/47 fatal callback failure. R2 routes the same deferred Action through the safe viewport preflight and existing error containment; all47 old owner and9 policy cases pass in Debug/Release without test-expected changes.
* Ten NoRef builds and real application repair/history/save-reopen/close cases pass;34 selected copies and ten PE/PDB pairs2316/2334 checked,18 generated sources unavailable. Fresh independent R2 review and global product/MIL acceptance remain pending.
* Rebuild the existing code-only source graph:7,740nodes/12,399edges/742communities, zero model tokens. Retain the failed export attempt; use only the documented process-local0.7.13 adapters, script unchanged and staging removed.

## 2026-10-25 — Publish completed WPF frames through the approved software fallback

* Remove four hardware-availability vetoes in the existing presentation/image owners; preserve slots, locks, copy completion, device-loss and retirement.
* Measured four policy Before reds, final Debug/Release9/9 policy and47/47 existing owner passes. Revise P5 explicitly; remove only three obsolete hardware prerequisites after observed failures.
* Four actual PE/PDB pairs bind sources and hosts, excluding two missing generated disk files; independent review found no confirmed P1/P2/P3, including actual raw Before/After and eight PE/PDB pairs. Synchronous pixel evidence is not asynchronous MIL or whole-product acceptance.
* Rebuild source graph using process-local compatibility with installed Graphify0.7.13:7,735nodes/12,389edges/743communities, zero model tokens; script unchanged, staging removed. Preserve two earlier tooling failures.

## 2026-10-25 — Measure intersection allocations against the same live renderer

* Replace unsupported fixed72B equality with exact measured baseline/full-frame equality.
* Retain live owner, all actual draws, zero-byte reuse, positive control and final warm readbacks.
* Focus4/4 and broad624/624 D/R pass; independent review has no findings, products unchanged.
* Qualify historical72B documentation; shared allocation regressions and WPF/product gates remain separate.

## 2026-10-25 — Correct three retained renderer test contracts

* Preserve randomized SSAO structure and actual fence-safe resource retirement; no product changes.
* Actual three-case Before red, D/R focused3 and neighbor25 green; Debug broad624 all pass.
* Release620/624 and isolated four intersection allocation assertions remain separately open.
* Source/PDB/DLL copies match; Graphify completes with17 partial-parser warnings; independent review confirms no findings.

## 2026-10-25 — Recover camera and selection-line test imports

* Bind two existing fixtures to actual restored namespaces; preserve all assertions and exact byte inverses.
* Complete original Core test project builds; Camera2 and WARPLine18 all pass with zero skips.
* Independent SOURCE/DATA review has no findings; eight protected parent Debug pins remain unchanged.
* Earlier three broad failures and WPF software-policy decision remain open; no product behavior changed.

## 2026-10-25 — Connect actual WPF frame admission

* Derive readiness and coherent allocation metrics from the selected live presentation owner.
* Raise the shared pre-frame event under the existing callback lifetime guard; retain camera discovery once.
* Preserve18 regression bytes:16 turn green, two WPF warm-transport failures stay open.
* Actual parent RenderTick order passes; physical foreground, reload and full product acceptance remain open.


## 2026-10-25 — Keep empty meshes out of native draw candidates

* Preserve GeometryValid when collecting candidates and retry native node attachment before its core shortcut.
* Retain hidden maintenance, child traversal, GPU-only admission and strict malformed-index validation.
* Measured seven unit passes and fourteen of seventeen WARP failures before the change; all 24 new cases pass after it.
* Broad scoped run: 601/604 pass; three pre-existing failures and two unrelated uncompilable fixtures remain open.
* Application visible readiness and full product acceptance are separate consumer gates.


## 2026-10-20 — Restore measured original diffuse intensity

* Compiled pinned original vertex/pixel sources with FXC and their original vs_4_0/ps_4_0 profiles.
* The original shader pair returns full (234,98,31,255) for the cached normal-free sphere in offscreen WARP.
* Replaced the earlier half-intensity fallback with full source color for missing/invalid normals.
* Valid-normal lighting, source materials and geometry remain unchanged; pixel expectations follow the measured oracle.

## 2026-10-20 — Diffuse helpers without normals

* Reproduced black output from original orange helper geometry with no normal channel in both output profiles.
* Guarded diffuse-shader normalization; missing normals retain finite half-intensity source color.
* Added ordinary/OIT/depth-peeling GPU coverage through the existing native pixel harness.
* Original sphere readback covers source color and both legacy/premultiplied profiles; geometry is unchanged.
* All 22 selected native pixel tests pass. Graphify regenerated: 10,886 nodes, 19,705 edges, 3,240 communities;
  zero model tokens and the existing 17 partial-parser warnings.

## 2026-10-19 — Pin shared ValidSphere dependency

- Fixed toolkit, importer, tests and example references at ValidSphere `0.3.1-preview`, matching MeshMeister.
- Updated the assertion dependency policy and bundle index; no renderer code or assertion predicates changed.
- The focused headless assertion-integration test passes, and CrossSectionDemo builds successfully with the pinned
  package. Main consuming application builds and Debug/Release migration regressions also pass; no visible UI ran.

## 2026-10-20 — WPF composition Phase 5 qualification

- Audited both presentation backends and original rendering contracts. Corrected additive coverage, omitted
  screen-space effects, collision reuse allocations, configured adapter selection and leaked native references.
- Corrected default/backend, deferred-rendering, MSAA/capture and demo-automation claims while preserving dated
  earlier evidence. The old swap-chain-canvas proposal is marked superseded.
- The [Phase 5 report](/testing/wpf-composition-phase5.md) records intermediate serial acceptance and actual
  GPU-clock/input/counter evidence, final multi-owner/queued recovery corrections and their qualification limits.
- Independent R8 closes the product delta without open P1/P2 findings. The fresh final build succeeds;
  195/195 final affected acceptance cases pass. Standard results are 854/862 with exactly the eight baseline
  failures, and all 24 additional standard cases pass. Allocation assertions and exclusions remain unchanged.
- WPF mesh and FXAA/Scene2D remain 160 bytes/frame; 1,000 idle calls and 1,024 settled generation polls allocate
  zero. Removing a continuous source leaves zero scene/copy/publication work across 64 more WPF pulses.
- Regenerated Graphify locally: 1,064 files, 10,888 nodes, 19,850 edges and 3,150 communities; zero model tokens,
  the same 17 partial-parser warnings and no remaining staging corpus. Updated plan, tasks and graph snapshot.
- Phase 5 is complete within the authorized feasible scope. Physical monitor/RDP/touch/device-reset qualification
  remains explicitly unavailable, alongside documented MSAA, scaled-capture and deferred-rendering limitations.

## 2026-10-19 — WPF composition Phase 4 verified

- Completed the public default-false presentation integration, original aliases/DPI/input contracts, borrowed
  manager resource epochs and retained shared-scene ownership. Findings F26–F34 and independent R6/R7 closure
  are documented in the [Phase 4 report](/testing/wpf-composition-phase4.md).
- A fresh full Rider build passed. Standard results are 830/838 with exactly the eight known baseline failures;
  all 101 additional standard cases pass. All 151 selected acceptance cases pass, including explicit hardware.
- Visible production-template composition, actual OS Button input, ZIndex, clipping, VisualBrush, Blur and Adorner
  pass while native counters remain idle. WPF mesh and FXAA/Scene2D measure 160 bytes/frame; idle, bridge and
  native Scene2D warm measurements remain zero. Existing assertions and allocation ceilings were preserved.
- Regenerated Graphify locally: 1,054 prepared files, 10,703 nodes, 20,095 edges and 2,819 communities; zero model
  tokens, the same 17 partial-parser warnings, staging removed. Updated the graph snapshot and architecture.
- The final hook check found no extension file. The unrelated Assimp feature pointer remains unchanged.
  Phase 5 remains unstarted, with physical fault/monitor/touch and full parity/performance limits disclosed.

## 2026-10-19 — WPF composition Phase 4 started

- User approved Phase 4 with parallel delegated tasks. Resolved the WPF-specific Spec-Kit context under
  `specs/002-wpf-composition-phase4`; the unrelated Assimp feature pointer remains unchanged.
- Integrated the public default-false backend, successful-initialization selection lock, DPI policy, shared
  renderer attachment leases and borrowed-manager resource epochs. The first integrated Rider build passed.
- Independent reviews identified shared removal invalidation, bounded retirement retry, nested dispatcher
  rescheduling and reentrant manager/capture findings. Corrections and serial runtime verification are in progress;
  the initial dedicated run passed 32/35 cases and exposed binding-coercion and layout-fixture corrections.
- Phase 5 remains outside this implementation authorization.
- Added the [Phase 4 verification report](/testing/wpf-composition-phase4.md) with actual visible composition
  measurements, review findings and the pending final gates; extended the phase plan with F26–F32.

## 2026-10-19 — WPF composition Phase 3 verified

- Integrated the productive borrowed-device GPU bridge, passive canvas and serial-aware presentation owner.
  Kept scene demand separate from GPU completion, copy and WPF publication; retained ready slots across retries.
- Preserved BGRA premultiplied coverage through geometry, OIT, effects, FXAA and Scene2D; isolated thirteen
  compiled shader variants to retain legacy descriptor contracts and application shader readers.
- Closed independent lifecycle, reentrancy, attachment and heap findings. Actual warm WPF mesh frames measure
  184 bytes/frame, FXAA/Scene2D 208, idle and native Scene2D preparation zero; lock retries match framework cost.
- Qualified exact allocation counters only in the Core test host, with nonconcurrent GC and a positive control;
  the documented runtime accounting defect is a plausible explanation for earlier intermittent extra bytes.
- Rider build passes; 729/737 standard cases pass with exactly the same eight baseline failures. All 82 new
  cases pass, including 27 explicit hardware cases. Physical fault, RDP and multi-adapter limits remain disclosed.
- Updated contracts and plan with F21–F25. Phase 4 public default-false selection remains behind approval.
- Regenerated the local source graph: 1,038 files, 10,230 nodes, 18,893 edges and 2,756 communities; zero
  model tokens, the same 17 partial-parser warnings, staging removed. Updated the durable graph snapshot.

## 2026-10-19 — WPF composition Phase 3 started

- User approved the productive bridge/output/canvas implementation and serial integration after P3.0.
- Froze bridge, passive canvas, output-mode and Scene2D notification APIs and disjoint child ownership before
  parallel work. Existing public HWND selection/default remains unchanged until Phase 4.

## 2026-10-19 — WPF composition P3.0 architecture contracts

- Recorded one D3D12 presentation owner and borrowed bridge/renderer boundaries before parallel implementation.
- Defined frame serials, strict render/copy/publication backpressure, alpha/capture/format contracts, generation-safe
  recovery, scene ownership and Scene2D notifications. Mapped architecture findings F14–F20 to tasks and checks.
- Kept P3.1–P3.4 behind the implementation gate; no source or runtime behavior changed.
- Independent contract review accepted `1913dab60` without must-fix findings; documentation/link/whitespace checks
  passed. P3.0 is complete and the parallel implementation packages remain unstarted.

## 2026-10-19 — WPF composition Phase 2 verified

- Integrated the shared native frame recorder and bounded demand coordinator through the actual HWND viewport.
- Reused scene preparation/cleanup storage and delegates; idle, coordinator and two-node preparation measure zero
  warmed allocations. Actual submitted mesh frames measure about 1.75 KB/frame under a tightened 2 KB ceiling.
- Independent reviews found and resolved candidate-list aliasing and failed-recording recovery; final delta has no
  unresolved blockers. The Rider build passes; all 57 new cases pass, with 674/682 standard cases passing and the
  same eight baseline failures. Production WPF and public default-false selection remain later phases.
- Graphify regenerated 1,021 files into 9,841 nodes, 17,265 edges and 2,884 communities, with zero model tokens;
  the existing 17 partial parser results remain disclosed. Phase 3 awaits explicit approval.

## 2026-10-19 — Phase 2 renderer and allocation contracts

- Approved the shared borrowed frame-target boundary and separate render-demand coordinator.
- Made low managed heap pressure an explicit implementation and independent review requirement, with
  warm-state allocation measurements and separate accounting for initialization, growth and capture.

## 2026-10-19 — WPF composition proof started

- Linked the approved phased composition plan and its historical review findings.
- Fast-forwarded to the requested local toolkit baseline and corrected four example import/namespace blockers.
- Rider build passes; standard baseline tests retain eight failures (617 passed / 625 total), documented separately
  from the new interoperability proof. No renderer integration or application changes are part of Phase 1.

## 2026-10-19 — WPF composition Phase 1 verified

- Proved D3D12 NT-shared BGRA through D3D11 GPU copies into two alternating D3D9Ex legacy-shared surfaces.
- All three explicit GTX 1070 tests pass, including actual WPF desktop RGB/alpha, immutable attached-image
  snapshots, resize/recreation and disposal. Independent integration and final-delta reviews found no blockers.
- Final standard suite preserves exactly the eight baseline failures (617/625 passed); no new failing test names.
- Graphify completed after final source formatting: 1,013 files, 9,691 nodes, 16,858 edges, 2,847 communities,
  zero model tokens. Existing 17 partial parser results remain disclosed. Phase 2 awaits explicit approval.

## 2026-10-18 — WPF composition handoff plan

* Added a standalone D3D12-to-D3DImage presentation plan with an interop proof checkpoint before integration.
* Preserves the existing native path and renderer; implementation and acceptance remain pending.
* Linked the handoff from the bundle index; no runtime or source changes.

## 2026-10-18 — Shared viewport widget overlay

* Moved the existing WPF/Win32 widget host into SilkToolkit with its public namespace and class body retained.
* Added the required explicit System import; Desktop forwards its former public assembly identity.
* Managed boundary test and all four unchanged native overlay tests pass. Original Helix binds eleven widget slots.
* Updated project concept and index; no alternative renderer or preprocessor switch added.

## 2026-10-18 — Empty geometry startup pass regression

* Reproduced the visible undefined-topology exception with an attached empty mesh and valid material.
* Reject ordinary empty buffers before pass creation; retain attachment, scene maintenance and later real drawing.
* Verified seven Core/GPU and six hidden viewport-host cases; visible Original startup repeated successfully.
* Updated project knowledge; WPF widget overlay adoption remains a separate integration item.

## 2026-10-18 — Application vertex and transparency boundaries

* Added native application buffer/vertex overrides and optional source material pass selection.
* Restored FOV and DefaultVRML source access without replacing existing storage or factories.
* Verified 71 targeted Core/transparency cases and 14 namespace/palette cases; Original application readback pending.
* Documented native test-friend access and updated project concepts/index.

## 2026-10-18 — Original host contracts on the native frame

* Exposed the actual viewport host, renderer-prepared hierarchy and fence-safe retained frame context.
* Preserved original/current name-based WPF bindings and native intersection subclass reuse.
* Headless checks: 29 Toolkit compatibility cases and nine Core hierarchy/GPU cases pass.
* Updated project concepts and index; full application and visible acceptance remain open.

## 2026-10-18 — Restore original public CLR and XAML namespaces

* Restored original toolkit type namespaces from the selected original Core/WPF/Assimp project imports.
* Restored original acronym spelling for 32 types; native Silk-only types and Silk assembly names remain.
* Updated source consumers, examples, global imports and templates mechanically; no wrapper type hierarchy
  or new preprocessor switches were introduced. No renderer algorithm or shader body was replaced.
* Thirteen headless CLR/XAML schema compatibility cases pass. MeshDesktop builds against the restored types.
* All three toolkit test projects compile. Assimp has 76 passing cases and two native glTF-key assertions that
  fail before any toolkit importer is called; those prerequisite failures are recorded separately.
* Original application member compatibility and rendering acceptance continue as a separate integration stage.

## 2026-10-18 — Attached 2D startup invalidation

* A visible Desktop startup reproduced a stack overflow in mutually recursive render/visual invalidation.
* Dirty-state propagation now terminates without re-entering layout; both attached-panel regression cases pass.
* Desktop rebuild succeeds; visible startup is repeated separately from treatment loading.

## 2026-10-18 — Remote branch integration

* Merged origin/silk-toolkit at 7344b9cf, retaining local renderer and ownership fixes.
* Adapted independent animation/PBR import and regression fixture types to SharpAssimp 6.0.12.
* Preserved profiled opaque rendering alongside the remote wireframe overlay and valid empty SSAO scenes.
* Desktop and affected import-test compilation are checked separately; test execution and native acceptance remain deferred.
* Imported model fixtures remain byte-identical to upstream, including their existing trailing whitespace.

## 2026-10-18

* **Fix**: Native preparation finishes hierarchy updates, calls existing non-render maintenance on living attached
  nodes including hidden descendants, then selects visible draws. Existing geometry/group/instance/batch hooks
  remain authoritative. Prepared hit-test octrees survive unchanged frames; non-hit-testable gingiva is excluded.
  In-flight frame skips run neither scene updates nor maintenance.
* **Fix**: Actual immutable selected-pair GPU inputs can attach and render without CPU line geometry. Applications
  retain genuine input bounds; ordinary geometry validation remains unchanged. WARP readback covers contact,
  independent poses, coarse false positives and additive XRay with indirect output.
* **Verification**: Final ordinary gates pass 431 SilkCore and 70 Toolkit cases. Hidden queued right-drag checks
  cover actual geometry/background camera movement before release, dispatcher liveness and outside release without
  capture changes. Parent affected Desktop selection passes 232 cases, with one explicit visible case skipped.
  ReSharper inspected the containing MeshMeister solution; the standalone Silk Rider context remains unavailable.
  XML/whitespace checks pass; generated source graph has 9,411 nodes and 16,761 edges with 17 existing parser limits.

* **Fix**: Transient mesh, line and full-screen effect draws share renderer-owned descriptor heap pages, leaving
  the ordinary scene budget intact. Each draw binds its actual heap pair, including intersection graphics after
  compute. Original glow6, border and XRay retain immutable per-draw constants and completed-fence reuse.
* **Fix**: Ordinary WPF composition polls one in-flight frame rather than waiting for its fence on the dispatcher.
  Explicit captures remain synchronous; resize and effect-catalog replacement defer resource changes safely.
  Completion notifications distinguish genuine completed empty frames from skipped ticks. Deferred resize errors
  use the existing renderer error boundary, and detached lifetime notifications are discarded after draining.
* **Verification**: Headless tests cover two-page selection pressure beside 100 ordinary meshes, native colors,
  depth/stencil preservation, fresh intersection compute and a deliberately gated WARP queue. The dispatcher and
  camera remain live while scene updates and binding reuse wait for completion. No visible window is opened.
  All 426 non-Hardware SilkCore and 68 non-Hardware Toolkit cases pass. Parent Desktop integration passes 241
  cases with one explicit visible case skipped. Affected builds, changed XML and whitespace checks pass.
* **Maintenance**: ReSharper inspects the actual containing MeshMeister solution. The standalone Silk Rider context
  is not open, so affected builds use CLI fallback. Existing style/analyzer warnings remain, including conflicting
  inherited/private-field naming policies. The source graph was regenerated with 9,378 nodes and 16,974 edges;
  its 17 existing parser limitations remain distinct from successful C# builds and tests.

## 2026-10-24 - Native-child current mouse buttons

- Add the current-button observation to the existing native input owner; preserve ordinary WPF fallback.
- Check viewport disposal before polling; retain all existing application foreground/capture guards.
- Verify8 focused and32 connected cases and rebuild the source graph with zero LLM tokens.
- Keep physical input and initialized-HWND disposal observations distinct from nonvisible fallback tests.

## 2026-10-23 — Native connected path strokes and attached Scene2D invalidation

- Document actual Direct2D geometry, widening/tessellation and the existing Sprite2D consumer, including
  callback lifetime, cache/failure/disposal, fill rejection and explicit physical-width responsibilities.
- Record the compatible fixed-size line degeneracy guard, thin noninteractive path wrapper and dispatcher-owned
  presentation metrics without treating them as readiness, Original optical or physical-input acceptance.
- Retain the measured attachment stack overflow and minimal shared dirty-leaf correction. Normal Core469/469
  and WPF63/63 include the unchanged original40 cases and six new attached-node invalidation regressions.
- Rebuild the code-only source graph through the repository script:994 source files,9,404 nodes,16,987 edges
  and zero token use. Its17 existing parser-partial files remain a structural-analysis limitation.

## 2026-10-23 — Pre-frame input application and viewport observations

- Add an admitted pre-recording callback with readiness/lifetime rechecks, retaining post-present behavior.
- Expose existing native DIP and current frame-readiness observations without another input route or timer.
- Retain parent60 headless and2 GPU checks for the initial hook separately from final pointer/readiness
  validation: normal native-pointer2/2 and actual ready/disposed/unready parent GPU lifecycle2/2.
- Preserve the missing-assets first attempt, normal restore/build retry, unavailable MCP fallback and
  independent review limits. The source graph was rebuilt;17 parser-partial files remain disclosed.

## 2026-10-23

* **Feature**: Declare dedicated Meshmixer PHONG vertex/pixel shaders and their shared include, retaining existing
  GPU streams, material constants and all generic/dental techniques. The caller supplies explicit native camera,
  normal and positional-light state; the vertex shader explicitly bridges OpenGL to Direct3D clip depth.
* **Packaging**: The normal DXC target generates the two modules and manifest entries. Exact inventory increases
  from123 to125; resource tests also require both names instead of weakening count/readability checks.
* **Boundary**: Shader packaging and application CPU/material tests do not establish original-window camera or
  physical GPU/pixel parity. No generated bytecode was manually edited.
* **Verification**: The normal strict texture/resource class passes138/138 after retaining the prior136/138
  exact-count baseline. The code-only graph rebuild completes with9,508 nodes/22,123 edges and zero token use;
  its17 parser-partial files remain a structural-analysis limit rather than compiler failures.

## 2026-10-19

* **Fix**: Distinguish native render-core ownership, geometry readiness and actual renderability. Mesh eligibility
  requires indices and reacts to index replacement/in-place updates. Native preparation uses IsRenderable,
  completes later-ready nodes and retains unready but already-owned resources for cleanup; GPU validation stays strict.
* **Fix**: Interpret inward frustum-plane normals as outward support directions at the perspective-fit boundary,
  avoiding reversed/too-close camera framing. No application-specific camera override or shader workaround.
* **Verification**: Actual MeshMixer viewport reproduced empty-highlight failure and bad framing before changes.
  WARP readback now covers empty/populated transitions and initial readiness; two new framing cases fail before
  and pass after. Full425SilkCore tests pass. Real original MIX and sparse two-object scenes render/frame correctly,
  including actual native face25 picking and cleared/restored highlights. Complete original/remake finite output
  comparison remains scoped to the application report, not general toolkit parity.

## 2026-10-17

* **Fix**: Filled material passes now use the owning mesh rasterizer state, including front-face convention,
  culling, fill and depth bias, in opaque and both transparency paths. Cache keys retain each state independently.
  This restores correct face-dependent custom shader lighting without changing shaders or material parameters.
* **Verification**: Three actual WARP culling regressions fail before the fix; all 32 selected native raster,
  wireframe, transparency, preparation, SSAO and post-effect tests pass. The overlay test now expects culling
  to hide both filled geometry and edges. Hardware Gingiva readback independently confirms front-face lighting.
* **Maintenance**: ReSharper inspected the containing MeshMeister solution; changed production statements have no
  warnings. The source graph was regenerated (9,287 nodes, 16,657 edges); its 17 pre-existing parser limitations
  remain separate from successful C# builds and tests. No visible window was opened.

* **Fix**: Reference-counted pool disposal callbacks retain the inserted key, serialize dictionary mutation and
  remove only their own resource. An old detached resource no longer evicts a newer entry under the same key.
* **Verification**: Two deterministic replacement regressions fail before the change; five pool regressions and
  the existing texture/resource selection pass afterward (141 CPU-only cases). Public signatures and automatic
  disposal policies are preserved. Rider production-file formatting and semantic inspection use the actual
  containing MeshMeister solution; the standalone Rider build endpoint is unavailable, so builds/tests use CLI.

## 2026-10-14

* **Fix**: Preserve direct geometry-child transforms in exported Assimp nodes and assign contiguous indices to
  actual geometry/material pairs instead of indexing the separate geometry cache. Skipped material-less geometry
  and shared geometry with multiple materials no longer produce invalid native mesh references.
* **Verification**: All 15 non-hardware SilkAssimp tests pass, including two targeted hierarchy/index regressions.
  Actual archived-treatment STL/Collada export and scene replacement pass with 1842 native frames and zero errors.
  Graphify regeneration was attempted again and remains blocked by the missing LLM API key.

* **Update**: Release cached resources for disposed mesh, point/line, volume, particle and screen-capture cores
  at the existing completed-fence frame boundary, preserving live owners and reusing descriptor ranges.
* **Verification**: Bounded allocator/ownership regression and descriptor tests pass. Actual desktop treatment
  replacement with archived geometry passes with 2032 GPU frames and zero render errors.
* **Limits**: The non-hardware SilkCore gate has 315 passing tests and two failures in unchanged shader-count
  assertions (103 expected, 123 embedded). Graphify regeneration is blocked by a missing LLM API key;
  no generated artifacts were edited. Rider/ReSharper tools were unavailable, so verification used the CLI.

## 2026-10-11

* **Backlog**: Added `/backlog/addtube-reimplementation.md` tracking the port of upstream #2251
  (`MeshBuilder.AddTube` reimplementation) to Silk.NET math. GitHub Issues are disabled in this
  repository, so the item (problem, upstream reference, scope, acceptance) lives in the knowledge
  bundle for later pickup.

## 2026-09-10

* **Update**: Migrated all 38 `ValidSphere` call sites to the `0.3.1-preview` API (`GuardNotNull()` →
  `AsGuardNotNull()`, `AssertNotNull(...).Value` → `AsNotNull(...)`); the `*-*` float in the five consumers
  resolves `0.3.1-preview`, and `Guard()`/`Is()`/`Range()`/`Satisfy()`/`AssertException` are unchanged.
* **Verification**: Zero-error solution build and the 361-test `Category!=Hardware` gate pass unchanged
  (13 SilkAssimp + 296 SilkCore + 52 SilkToolkit), preserving the `ArgumentNullException`/`AssertException`
  failure contracts.

## 2026-09-08

* **Update**: Removed the `External/Assertions` git submodule and switched all five consumers
  (`SilkCore`, `SilkToolkit`, `SilkAssimp`, `SilkCore.Tests`, `CrossSectionDemo`) to the `ValidSphere`
  `0.2.0-preview.4` NuGet package; dropped the subproject from `Source/SilkToolkit.slnx`.
* **Verification**: Zero-error solution build and the 361-test `Category!=Hardware` gate pass unchanged,
  proving the package covers the used `GuardNotNull`/`AssertNotNull`/`Guard().Range`/`Is().Satisfy` surface.

## 2026-09-07

* **Fix**: Restored DX12 cross-section clipping by uploading the eight plane controls and cutting operation to the
  shared `b6` buffer, and initialized the default labelled ViewCube texture during DX12 technique resolution.
* **Update**: Advanced `External/Assertions` to ValidSphere `v0.1.0-preview.1`, added it to the solution, and migrated
  guards and invariant assertions to the current fluent API while preserving exception contracts.
* **Verification**: Rider build and all 346 `Category!=Hardware` tests pass; the `CrossSectionDemo` live smoke visibly
  clips the model and renders the colored, labelled ViewCube. Graphify reports 940 files, 12,106 nodes, 19,202 edges,
  and 3,055 communities.
* **Fix**: Corrected `DynamicPointsAndLines` to create `2 * (n - 1)` line indices and synchronized a late-bound
  viewport effects manager into the DX12 presentation surface, eliminating its line-index and overlay-billboard
  render exceptions.
* **Fix**: Completed the odd-sized point-color stream in `DynamicTextureDemo`, preserving the shared validation
  that rejects genuinely incomplete geometry streams.
* **Verification**: Rider build, ReSharper diagnostics, the 344-test standard gate, and a ten-second
  `DynamicPointsAndLines` and `DynamicTextureDemo` startup/render smokes pass. Graphify now reports 940 files,
  12,058 nodes, 19,134 edges, and 3,049 communities.
* **Verification**: Repeated the final solution build, 344-test `Category!=Hardware` gate, six-demo startup/render
  smoke, source-name hygiene scan, and `git diff --check`; all automated closure gates remain green. The visible
  hardware interaction and consented live Desktop Duplication checks remain manual.

## 2026-09-06

* **Update**: Completed the automated Phase 5 DX12-only source cutover by removing the remaining native D3D11
  handle, shader, state, view, resource, material-variable, pool, and `DeviceContextProxy` paths while retaining
  the isolated Desktop Duplication source and data-only public descriptions.
* **Update**: Restored D3D11-free billboard/text-atlas generation through the WPF software bitmap path, prepared
  text billboards before DX12 upload, treated empty billboards as zero-draw geometry, and matched post-process and
  depth-peeling resources to the presentation texture format.
* **Verification**: The solution builds with zero errors; the `Category!=Hardware` gate passes 344 tests; six
  central demos complete clean five-second startup/render smokes without error diagnostics; direct D3D11 source
  use is confined to `Native/D3D11DesktopCaptureSource.cs`.
* **Verification**: Refreshed the 940-file Graphify database to 12,054 nodes, 19,154 edges, and 3,045 communities.
  Visible presentation, resize/input behavior, and interactive Desktop Duplication remain manual gates.

## 2026-08-26

* **Update**: Isolated Desktop Duplication from the shared D3D11 device wrapper and removed unused DXGI handles,
  legacy OIT/depth-peeling/SSAO render orchestrators, never-created D3D11 resource-pool implementations, and the
  closed `SharpDX.Toolkit.Graphics.Texture*` D3D11 GPU island while retaining CPU image/DDS/WIC decoding.
* **Update**: Removed the four public legacy `DeviceContextProxy` render dispatches from `SceneNode` and the
  corresponding empty dynamic-cube-map dispatch loops, while retaining the productive DX12 traversal.
* **Update**: Reconciled the resumable Phase 5 plan with the committed cutover state: closed completed WPF and
  DX12 resource work, split completed presentation removal from the remaining `RenderCore` boundary, listed all
  eight legacy D3D11 handle files, and aligned the standard gate with the current `Hardware`/`DX12` opt-in rule.
* **Verification**: Recorded the 321-warning/zero-error solution build across all 43 examples, the green 338-test
  repository standard gate and 29 focused cutover contract cases, and the remaining nine-file D3D11 source
  inventory before the matching `RenderCore` boundary is removed; refreshed the 986-file Graphify database to
  12,742 nodes, 21,970 edges, and 2,518 communities.

## 2026-08-25

* **Update**: Completed DX12 migration Phase 4.2 with productive 1D/3D textures, tessellation, shadow depth,
  volume rendering, and GPU compute particles plus focused CPU, contract, and WARP coverage; Phase 4.3 is active.

## 2026-07-08

* **Initialization**: Created the OKF bundle under `knowledge/`.
* **Creation**: Added repository, build, architecture, project, and OKF specification concepts.

## 2026-07-09

* **Update**: Changed ShaderBuilder knowledge to document `JeremyAnsel.HLSL.Targets` as the stable DX11 `.cso` path and the additive `SilkToolkit.ShaderBuild` DXC/SM6 `.dxil` targets path.
* **Update**: Added ShaderBuilder DXC inventory behavior for `DxcCompileAll=true` and incremental `.dxil` output.
* **Update**: Added generated `.dxil` resource handoff from ShaderBuilder into SilkCore `Resources\DX12`.
* **Update**: Added SilkCore embedded DXIL loading through `UWPShaderBytePool.ReadDxil`.
* **Update**: Enabled full ShaderBuilder DXIL generation during normal builds via `DxcCompileAll=true`.
* **Update**: Added isolated SilkCore Direct3D12 native device/command/fence/root-signature foundation.
* **Creation**: Added backlog concept for the second pure-WPF `IRenderCanvas` implementation (`DPFCanvasSwapChain` + `HwndSwapChainHost`) as a switchable alternative to the WinForms-based `DPFSurfaceSwapChain`.

## 2026-07-20

* **Creation**: Added the xUnit v3 test strategy for SilkCore, SilkToolkit, and SilkAssimp, including local commands and non-blocking 70% coverage reporting.

## 2026-08-01

* **Update**: Embedded the upstream OKF v0.2 specification and aligned the repository guidance and bundle index with OKF v0.2.
* **Initialization**: Added the generated graph database workflow for the `knowledge/` bundle.
* **Initialization**: Built the project source knowledge graph with 7,668 nodes, 17,157 edges, and 422 communities; normalized all source paths to `Source/...`.
* **Creation**: Added the reproducible `tools/build_graphify_source.py` builder and its OKF concept documentation.
* **Creation**: Added the phased C#/.NET coding-conventions policy covering LoggerLib, Assertions, analyzer enforcement, tests, and additive library compatibility.

## 2026-08-02

* **Update**: Documented Rider MCP-first build and deterministic test execution with `dotnet` fallback rules, plus ReSharper diagnostics, quick-fix, formatting, and semantic navigation guidance.

## 2026-08-07

* **Update**: Allowed compact property XML documentation and omitted redundant inherited-member documentation in Rider.

## 2026-08-18

* **Update**: Replaced the DX12 preview backlog with the active, resumable full DX12/DXC cutover plan, including per-phase tests and a mandatory checkpoint.
* **Update**: Completed the DX12 runtime-core phase with deterministic resource, descriptor, barrier, fence,
  WARP readback, and device-recreation coverage; advanced the active checkpoint to WPF presentation.
* **Update**: Completed the automated pure-WPF DX12 presentation phase with HWND, DPI/input, flip-model,
  resize, readback, and repeated lifecycle coverage; advanced the active checkpoint to DXC-only shaders.

## 2026-08-23

* **Update**: Added the first productive 2D `TextureModel` to DX12 upload/SRV bridge with loader lifecycle,
  decoded-image, raw-data, WARP sampling, failure-cleanup, and non-100-percent DPI lifecycle coverage.
* **Verification**: Recorded the green 238-test standard gate and refreshed the 1,036-file Graphify database.
* **Update**: Extended the DX12 texture-model bridge to complete mip chains, arrays, BC1 DDS resources, and
  cube maps with selected-subresource WARP readback and validation coverage.
* **Verification**: Recorded the green 243-test standard gate and refreshed Graphify to 12,541 nodes,
  22,290 edges, and 1,913 communities.
* **Update**: Added shared DX12 geometry, matrix-instance, and texture resource management plus a
  DX11-independent attach/detach and descriptor-bound draw path for existing geometry render cores.
* **Verification**: Recorded the green 247-test standard gate and refreshed the 1,037-file Graphify database to
  12,599 nodes, 22,381 edges, and 1,934 communities.
* **Update**: Added contiguous per-draw DX12 descriptor tables, initialized fallback CBV/SRV/UAV/sampler slots,
  camera/model constant-buffer uploads, and an existing MeshRenderCore WARP draw through the Colors pass.
* **Verification**: Recorded the green 251-test standard gate and refreshed the 1,038-file Graphify database to
  12,639 nodes, 22,481 edges, and 1,943 communities.
* **Update**: Added exact DX12 cbMesh preparation and opaque/tessellation pass selection for existing diffuse,
  Phong, and PBR materials, including TextureModel/SRV/sampler register binding and MeshNode propagation.
* **Verification**: Added a deterministic existing-material diffuse-texture WARP draw, recorded the green
  253-test standard gate, and refreshed Graphify to 12,660 nodes, 22,551 edges, and 1,956 communities.
* **Update**: Added exact DX12 b3 uploads from the existing eight-light model and wired the buffer into
  MeshRenderCore draws.
* **Verification**: Added byte-layout and parameterized Phong/PBR ambient-light WARP coverage, recorded the
  green 256-test standard gate, and refreshed Graphify to 12,666 nodes, 22,568 edges, and 1,945 communities.
* **Update**: Added exact point/line b4 preparation, SceneNode-to-core material propagation, complete descriptor
  bindings, and productive DX12 traversal for existing PointLineRenderCore instances.
* **Verification**: Added parameterized point/line geometry-shader WARP coverage, recorded the green 259-test
  standard gate, and refreshed Graphify to 12,685 nodes, 22,637 edges, and 1,961 communities.
* **Update**: Added DX11-independent CPU preparation, cached geometry/texture ownership, t0/s7 bindings, and
  productive DX12 geometry-shader draws for existing single- and multi-image billboard models.
* **Verification**: Added billboard CPU contracts and a deterministic repository-DXIL WARP readback, recorded
  the green 260-test standard gate, and refreshed Graphify to 12,728 nodes, 22,669 edges, and 1,954 communities.
* **Update**: Added productive DX12 `BoneSkinRenderCore` traversal through shader-equivalent weighted CPU
  transforms, animated buffer updates, material/instance bindings, and a parser-safe split of the legacy buffer
  owners; GPU morph-target and stream-output resources remain explicit follow-up work.
* **Verification**: Added weighted-transform, invalid-index, node/frustum, and translated-mesh WARP coverage,
  recorded the green 262-test standard gate, and refreshed the 1,039-file Graphify database to 12,752 nodes,
  22,737 edges, and 1,978 communities without syntax-recovery warnings.
* **Update**: Extracted the existing opaque/transparent camera-frustum selection into one renderer-independent
  scene-node contract for reuse by the productive DX12 render-host traversal.
* **Verification**: Added real in/out mesh-bound and disabled-culling coverage, recorded the green 263-test
  standard gate, and refreshed the 1,040-file Graphify database to 12,757 nodes, 22,740 edges, and 1,965
  communities.
* **Update**: Added a productive host-lifetime DX12 scene renderer with DX12-only SceneNode attach/detach,
  existing default geometry-model creation, ordered visibility traversal, per-core bindings, and deterministic
  resource cleanup.
* **Verification**: Added a real visible/culled MeshNode WARP traversal with repository-DXIL pixel readback and
  descriptor cleanup, recorded the green 264-test standard gate, and refreshed the 1,041-file Graphify database
  to 12,776 nodes, 22,795 edges, and 1,969 communities.
* **Update**: Integrated the host-lifetime scene renderer and shader-visible heaps into the real WPF HWND
  swap-chain back-buffer, viewport, present, and fence lifecycle.
* **Verification**: Upgraded the three-cycle WPF/WARP surface lifecycle test from clear-only presentation to
  real MeshNode scene recording, kept the 264-test standard gate green, and refreshed Graphify to 12,787 nodes,
  22,824 edges, and 2,004 communities.
* **Update**: Added a host-lifetime DX12 scene-pass catalog that resolves existing mesh, bone, line, point, and
  billboard nodes to their declared technique/pass/topology and caches the matching root signature and PSOs.
* **Verification**: Added direct pass-mapping coverage and exercised automatic resolution in the repeated WPF
  scene lifecycle, recorded the green 265-test standard gate, and refreshed the 1,042-file Graphify database to
  12,804 nodes, 22,846 edges, and 1,968 communities.
* **Update**: Added the owned DX12 D32/S8 presentation depth target, DSV creation/clear/binding, resize-safe
  recreation, declared scene-pass depth/stencil states, and pass-only mesh-material constant-buffer support.
* **Verification**: Upgraded scene traversal to prove reverse-order near/far occlusion on WARP, added invalid
  depth/resource/descriptor/clear contracts, kept the repeated WPF resize lifecycle and all 265 standard tests
  green, and refreshed Graphify to 12,815 nodes, 22,866 edges, and 2,019 communities.
* **Update**: Connected the existing `Viewport3DX` swap-chain option to the productive DX12 surface, composition
  loop, current item scene trees, opaque/transparent order, active camera, physical viewport, and frustum.
* **Verification**: Added exact camera-transform coverage plus a real themed Viewport3DX/WARP scene frame,
  recorded the green 267-test standard gate, converted three parser-incompatible C# 14 accessors without
  behavior changes, and refreshed Graphify without syntax recovery to 12,858 nodes, 22,992 edges, and 2,026
  communities.
* **Update**: Collected existing visible ambient, directional, point, and spot scene nodes into the shared DX12
  light payload and bound the current validated environment cube map through t20/s4 with b3 mip metadata.
* **Verification**: Added light-order/transform/cap CPU coverage plus cube/non-cube WARP resource-lifecycle
  coverage, recorded the green 269-test standard gate, and refreshed Graphify to 12,884 nodes, 23,026 edges,
  and 2,020 communities.
* **Update**: Routed native DX12 child-window mouse and first-contact touch messages through the existing
  viewport hit-test, current-position, mouse-wheel, input-binding, and camera-gesture implementations.
* **Verification**: Added exact configurable-gesture mapping plus real WPF/WARP HWND press/move/release/wheel,
  DIP event, camera zoom/rotation, and touch-filtering coverage; recorded the green 270-test standard gate and
  refreshed Graphify to 12,896 nodes, 23,042 edges, and 2,013 communities.
* **Update**: Added shader-equivalent morph-target offset/pitch/weight preparation before the existing productive
  DX12 CPU bone transform, removing the previous non-zero-morph rejection from `BoneSkinRenderCore`.
* **Verification**: Added multi-target indexing, basis, invalid-payload, and combined morph/bone WARP coverage;
  recorded the green 271-test standard gate and refreshed Graphify to 12,903 nodes, 23,059 edges, and 2,036
  communities.
* **Update**: Added validated D3D12 stream-output target binding and structured buffer SRV creation as the native
  foundation for the existing t40/t60-t62/b9 GPU skinning precompute pass.
* **Verification**: Added WARP coverage for structured ranges, SO resource state/ranges, binding/unbinding, and
  device health; recorded the green 272-test standard gate and refreshed Graphify to 12,906 nodes, 23,064
  edges, and 2,025 communities.
* **Update**: Added per-core b9/t40/t60-t62 bone/morph uploads and a validated, growable stream-output vertex
  allocation while preserving the current CPU-skinned productive draw until the precompute PSO is wired.
* **Verification**: Added compact-payload CPU assertions and WARP byte-layout, validation, state, growth, null-SRV,
  descriptor-cleanup, and device-health coverage; recorded the green 273-test standard gate and refreshed the
  1,043-file Graphify database to 12,927 nodes, 23,117 edges, and 2,041 communities.
* **Update**: Replaced the productive CPU bone/morph preparation with the existing DXIL
  `PreComputeMeshBoneSkinned` point-list stream-output pass, including bone-ID input, the required filled-size
  counter, catalog/scene wiring, and indexed consumption of the generated `DefaultVertex` stream.
* **Verification**: Added focused CPU and WARP coverage for counter validation, pass caching, bone-ID rejection,
  complete GPU-written vertex count, combined morph/bone output readback, and final material rendering; recorded
  the green 274-test standard gate and refreshed the 1,043-file Graphify database to 12,949 nodes, 23,157 edges,
  and 2,054 communities.
* **Update**: Completed DX12 Phase 4.2 with 1D/3D textures, Phong/PBR/tessellation, typed shadow depth,
  volume passes, and GPU compute-particle simulation/drawing through existing repository DXIL.
* **Update**: Completed DX12 Phase 4.3 with resize-safe weighted OIT and depth peeling, SSAO, FXAA, bloom,
  outline, and ordered XRay recording. Fullscreen draws now use frame-local descriptor tables, and DX12 pass
  creation preserves the declared stencil reference instead of silently binding zero.
* **Verification**: Eight focused Phase 4.3 CPU/WARP tests pass for transparency, ping-pong/order, alpha/depth,
  outline, XRay stencil/depth, and finite SSAO output. Full solution, standard-suite, Graphify, Rider, and hardware
  gates remain scheduled after the remaining Phase 4 packages.
* **Update**: Completed DX12 Phase 4.4 by routing existing Scene2D shapes, encoded images, and DirectWrite-shaped
  Unicode text through the repository Sprite2D DXIL pass, with a growable host-lifetime glyph atlas and inherited
  transform/clipping traversal after 3D post-processing.
* **Verification**: Focused unit and WARP checks cover glyph caching and shaping, stable atlas growth, Unicode,
  sibling order, inherited clipping, encoded image sampling, solid geometry, resize, and atlas/resource release.
* **Update**: Completed DX12 Phase 4.5 by isolating lazy D3D11/DXGI Desktop Duplication behind a CPU-owned BGRA
  frame boundary and transferring captured frames into productive DX12 screen-pass textures. Output changes,
  timeouts, failed starts, crop/aspect behavior, and deterministic release are handled without loading D3D11 on
  normal renderer startup.
* **Verification**: The complete DX12 runtime class passes 100/100 automated tests with one explicit interactive
  capture test not run; all 14 DX12 texture-model tests, 303 standard tests, the solution build, Graphify over
  1,053 sources, and `git diff --check` pass. Phase 4 is complete and Phase 5 is the resumable next checkpoint.
* **Update**: Started Phase 5 example cutover by making `DeferredShadingDemo` explicitly select the productive
  DX12 swap-chain surface and represent its missing deferred technique without constructing a legacy D3D11
  effects manager.
* **Verification**: The focused demo build passes with zero errors, and an eight-second hardware startup smoke
  produced a responsive `Deferred Shading Demo` window with empty standard output/error, no D3D11 initialization,
  and no missing-`vsMeshDefault.cso` exception. `RenderDeferred` remains a named `NullTechnique`, so deferred
  shading itself remains unavailable.
* **Update**: Hardened the Phase 5 DX12 example path by treating empty optional mesh texture/color collections as
  absent and by logging every handled `Viewport3DX` render failure through the configured console logger before
  the existing event and viewport-message handling.
* **Verification**: Focused WARP and WPF tests cover empty-stream default upload, partial-stream rejection, and
  console output including exception text. The 305-test standard suite and zero-error solution build pass; a
  ten-second `DeferredShadingDemo` hardware smoke remains responsive with empty standard output/error and no
  viewport exception. Graphify refreshed 1,053 sources to 13,324 nodes, 24,482 edges, and 2,085 communities.
* **Update**: Advanced Phase 5 to one WPF HWND/DX12 `Viewport3DX` path; removed legacy D3D11 hosts, render
  buffers, D3DImage/WinForms presentation, `IRenderHost`, and obsolete WinForms/off-screen examples. DX12 now
  owns screenshot readback, custom scene-node technique selection, and WARP presentation tests. Desktop
  Duplication now owns its raw lazy D3D11 device/context/staging handles without the renderer device factory.
* **Verification**: The zero-error solution build covers all 43 SilkToolkit examples. The standard suite now
  excludes only hardware and passes 308/308 before the final capture-island lifecycle additions. Reflection
  contracts keep removed host/canvas APIs absent, capture conversion covers padded RGBA-to-BGRA rows, and
  Graphify refreshed 1,007 sources to 12,908 nodes, 22,694 edges, and 2,351 communities.
* **Update**: Replaced the split legacy/DX12 `RenderCore` attachment state with one canonical lifecycle and removed
  its D3D11 technique, device, update, and render boundary plus the derived legacy implementations. Public
  `SceneNode.Detach()` now also releases cores attached by the DX12 traversal.
* **Verification**: The solution builds with zero errors; 33 cutover contracts, 102 DX12 runtime checks, and all
  342 standard tests pass. Graphify refreshed 986 sources to 12,647 nodes, 21,496 edges, and 2,510 communities;
  the interactive hardware capture remains intentionally excluded.

## 2026-10-15 — Native intersection generations and offline source graph

- Added the genuine selected-pair/shared-buffer D3D12 compute, append and indirect line path using existing
  renderer owners and fence-safe resource retirement. Headless WARP/complete SilkCore checks pass323.
- Corrected two stale103-resource expectations to the already declared123 shader package, retaining exact
  manifest/readability checks and requiring the consumed intersection resources.
- The source graph builder now calls deterministic AST/build/cluster/report APIs directly, without an LLM
  credential preflight or process pool. Fresh graph:960 prepared files,9,191 nodes,21,132 edges,465 communities,
  zero model tokens;17 source files remain partially parsed. Generated files were rebuilt by the script.
- Initial CLI failed without a backend key. A later standard32-worker run was explicitly stopped; the bounded
  single-process run succeeded and cleaned its verified staging directory. No source was sent to an LLM.


## 2026-10-16 — DXC include and metadata invalidation

* Fixed the existing shader target's Common-only dependency list: local HLSL/HLSLI, imported project/target and
  compiler/runtime inputs now invalidate output, including PS helper changes. A write-only-when-different stamp
  tracks evaluated compile options, stage/entry/output metadata and include additions/removals.
* Actual DXC fixture reproduces the old include-only miss and passes13 corrected controls with genuine skipped
  compiler batches on unchanged builds. No generated product DXIL is manually edited; SM6 profiles/resources,
  current entry aliases and the public runtime contract remain unchanged.
* Updated ShaderBuilder concept/index/log. Rider MCP tools are unavailable in this session; affected verification
  uses the CLI. Full shader semantics/GPU/visible/cold application acceptance remains explicitly separate.

* **Graphify verification**: The repository code-only script completed after the target change:973 source files,
  9,125 nodes,16,989 edges and2,489 communities, with0 LLM tokens. Its parser reports17 partially extracted
  source files; this graph is navigation evidence, not complete C# syntax/API certification. Generated artifacts
  were created only by the script; no generated output was manually edited.


## 2026-10-16 — Assimp primitive export and material/resource boundaries

* Corrected line/point face arity, index validation and internally scoped exporter context cleanup, with temporary
  scene animation cleanup. External context ownership and prior hierarchy/material-index corrections remain.
* Corrected independent metallic/roughness import and parent-directory texture-path joining. Native glTF and
  primitive file/blob fixtures exercise actual AssimpNet5beta1; exact internal allocation counters remain unproved.
* Current source graph was last regenerated after the shader-target change; regeneration follows the remaining
  active animation/noise source batch. No generated graph artifact is edited by hand.

## 2026-10-16 — Animation and noise integration

Integrated independent TRS timeline/default/interpolation fixes, restored the mutable source export tick rate,
and fixed signed noise lookup, completed-field normalization and concurrent permutation ownership. Fresh owning
Assimp70 and noise29 cases pass. Shared documentation states source assumptions and acceptance limits.
Graphify regenerated this composed batch: 979 files, 9,218 nodes, 16,366 edges and 2,640 communities, zero model tokens. The existing 17 partial parser results remain disclosed; no visible application or producer was launched.

## 2026-10-17 — Native mouse route and restoring runtime references

- Made the interactive native surface an actual hit-test recipient and consumed wheel default propagation.
- Reused WPF InputManager preview/bubble, tool/camera bindings, click counts and capture with original DIP coordinates.
- Toolkit58 headless, Desktop23 headless and one explicitly demanded VisibleUI boundary check pass; real Desktop
  wheel/selection/outside release and popup click work at175%. Physical touch/SpaceMouse remain unverified.
- Replaced same-version CodeDom/CSharp cache HintPaths with restoring PackageReferences; affected builds pass.
- Graphify regenerated982 source files into9248 nodes/16457 edges/2616 communities, zero model tokens;
  existing17 partially extracted files remain disclosed. Rider/ReSharper were unavailable; CLI fallback used.

## 2026-10-17 — Source two-key dictionary correction

- Restored pair-specific overwrite/indexer/ContainsKey and corrected the original swapped-value equality defect.
- Added original public carriers through GetPairs while retaining existing tuple enumeration/LINQ/bool Remove.
- Parent22 owning headless cases pass; exact three-path source/parent raw replays and unchanged-prefix proof retained.
- Graphify regenerated984 files into9264 nodes/16366 edges/2696 communities with zero model tokens; existing17
  partial parser files remain disclosed. No generated output was hand-edited; Rider/ReSharper were unavailable.

## 2026-10-18 — Scene descriptor paging and external profiler markers

- Reused the existing paged table allocator for ordinary mesh/point-line and immutable peeling bindings, preserving fence ownership.
- Added opt-in official PIX command-list regions, native object names and actual scene/effect/shared descriptor counters.
- Added a headless pressure regression reproducing the original heap-exhaustion exception; visible performance capture is separate.

## 2026-11-02 — Fence-reusable collision publications

SilkCore and the bundle index document capacity-bounded candidate/pose updates after the host frame fence,
whole-generation invalidation boundaries and native allocation-only WARP coverage without queue submission.

## 2026-11-02 — Empty annotation lines

* Prepare absent/empty line indices as zero segments with both streams empty.
* Preserve actual index validation and reject incomplete endpoint pairs.
* Add CPU-only zero/one/two-marker, cross, clear/repopulate and invalid-index regressions.
* Record the preparation contract in SilkCore and the bundle index; no native device is required.

## 2026-11-02 – Validate native collision dispatch dimensions

* Check nonempty intersection batches before native allocation against 65,535 groups of 512 threads.
* Preserve valid dispatches, original kernels, candidate selection, append and indirect draw semantics.
* Build targeted test host: zero errors; twelve CPU-only cases pass without GPU work or visible UI.
* Update the SilkCore concept and bundle index; no physical-GPU or application-freeze cure claimed.

## 2026-11-02 – Bounded collision diagnosis

SilkCore concept and index describe nonfatal oversized-publication rejection, workload metadata and
bounded WPF fence/submission diagnostics through the existing consumer logger adapter. Native guards
remain; no GPU reproduction or freeze repair is claimed.

## 2026-11-02 – Billboard preparation and descriptor ownership

Integrate the billboard resource concept into the shared index and SilkCore concept. Prepare the current
geometry before texture binding, explicitly bind null t0 for absent textures and clear registered texture
descriptors before releasing registrations. Fourteen targeted CPU/source billboard and line cases pass;
native descriptor/glyph/WPF acceptance and application freeze recovery remain unverified.

## 2026-11-02 – Original TopMost overlays

SilkToolkit concept and index document restored TopMost classification and depth-only/main-camera state
boundaries alongside existing ScreenSpace passes. CPU ownership and verified WARP text/mesh pixel tests
cover inheritance, occlusion, transparent material selection and nested/multiple groups without windows.
No changes to existing billboard lifetime or application label jobs; no visible presentation qualification.


## 2026-10-25 - Bound explicit/deferred WPF disposal and retain application previews

- Finish image ownership only after real detach/Unlock, before the retained bridge query drain.
- Route existing deferred disposal through the same bounded safe viewport preflight; old owner47/policy9
  D/R contracts and real application cycles pass, without changing lock or timeout guards.
- Independent R2 exposed application-side early preview disposal; the separate Window R3 retention fix
  and two measured D/R red-to-green cases close that gap. The stronger case checks actual Closed/disposal.
- Fresh independent R3 review reports no new P1/P2/P3; old input failures and product/MIL limits remain.
  The previously recorded source graph remains current: this final update changes documentation only.


## 2026-10-25 - Preserve shared scene depth for actual Inspector regions

- Route the existing post-scene group through source regions, helper lines and helper faces without a depth clear.
- Preserve non-Inspector ScreenSpaced/FXAA order and reuse the shared PHONG lighting calculation/upload owner.
- D/R nine frame cases retain all six old cases and add three; owner 47 cases pass. Actual application region
  three and close one pass per configuration. No native GL/D3D AA/bias or complete product acceptance.
- Record the unchanged intermittent first lock-pressure draw and failed physical cursor restoration separately;
  fresh actual source/data review remains pending, with no weakened assertions or speculative product fix.
- Regenerate the source graph: 7,756 nodes / 12,431 edges / 722 communities, zero model tokens; unchanged builder.


## 2026-10-25 - Record actual Inspector helper-face depth finding

- Independent actual review traced the current sphere node to ordinary Mesh/Diffuse LEQUAL instead of native LESS.
- Preserve the global diffuse contract; a scoped application pass and first regression measurements are pending.
- Earlier full helper-depth preservation is withdrawn; shared depth, width and FXAA evidence remains bounded.
- Lock-pressure and cursor-cleanup evidence stays open; no new toolkit code or run claim in this update.


## 2026-10-25 - Verify the application helper-face LESS correction

- Application-only technique binding copies Diffuse with LESS/write; global Diffuse remains LEQUAL.
- Two actual pass/equal-depth regressions turn red to green per D/R; region three, close one and broad 1,381 pass.
- Missing TEMP-host inputs were added through MSBuild content links; host DLL/PDB remain unchanged.
- Fresh independent R2 source/data checks completed; formal report pending. WPF/input and full-product limits stay open.
- No toolkit code delta, so the previously generated source graph remains current.


## 2026-10-25 - Close the bounded independent helper-face R2 review

- Full actual-source/data review and parent read confirm the application LESS correction without new findings.
- Preserve open lock-pressure, physical cursor-cleanup and complete-product boundaries; no code or rerun in this update.


## 2026-10-25 – Separate WPF lock-pressure test phases

- Preserve 39 original ready-slot check lines while entering the borrow immediately after accepted submission.
- Add a real retained-publication lock case with request-backed rebind accounting and one fresh red frame.
- Actual-source D/R two direct and ten policy cases pass; retain R1's overstrong post-await counter failure.
- Four PE/PDB pairs: 380 documents, 378 current matches, two generated sources missing; products unchanged.
- Source graph regenerated with the unchanged builder; independent final review and historical causes remain open.


## 2026-10-25 – Complete the independent lock-phase review

- Actual Source1 and full inverse, all 39 original check lines and D/R two direct/ten policy cases confirmed.
- No new confirmed source/data findings; historical failures and asynchronous MIL/product limits remain.
- Raw LF Gitblob and preserved CRLF worktree inverse are explicitly distinguished; no EOL/config change.

## 2026-11-02 - Integrate Helix collision and overlay fixes with published history

- Preserve the complete nine-commit remote advance through f0ade9fc2 alongside the local collision,
  billboard, empty-line, bounded-diagnostic and TopMost fixes; no history replacement.
- Retain post-scene depth-preserving traversal and existing conditional FXAA/overlay ordering.
  Align the ScreenSpace fixture with the flattened overlay stream, preserving its pixel assertions.
- Remove the per-frame diagnostic LINQ enumerator allocation. The existing collision regression now
  measures identical intersection and empty-frame allocations (18,432 bytes across 256 frames).
  Its pose-only frame retains the generation; changed batch layout, geometry and detach still replace it.
- Integrated Debug builds of both test hosts and the Helix consumer succeed. Targeted Core tests pass
  46/46; frame-renderer tests pass 12/12, including offscreen WARP. No visible UI or application start.
- Reuse earlier unaffected validation; no full suite, hardware acceptance, package/version change or
  Graphify regeneration in this commit/push task. Rider/ReSharper tools are unavailable in this session.
- Maintain both sides of the OKF concepts, index and log; check new concept provenance links and staged
  whitespace. The parent repository gitlink remains for its coordinator to record separately.

## 2026-11-03 - Bounded invalidated curve-frame measurements

- Add three windowless WARP theories to the existing offscreen frame-renderer host, verifying
  the actual software adapter before submission and every mesh interior pixel in twenty frames
  per public invalidation API. Curve/marker/glyph mutations, null/empty geometry and requests
  during preparation retain the ordinary mesh. No product source changed for this task.
- Debug test-host build succeeds; 34 focused curve/demand/TopMost tests pass. No hardware,
  window, application or WPF bridge initialization. Full presentation dropout remains open.
- Update toolkit concept and index, retaining the offscreen/WPF evidence boundary. Regenerate
  Graphify from 1084 sources: 11231 nodes, 20461 edges, 17 existing partial-parser warnings.

## 2026-11-03 — Bounded publication observation

SilkToolkit concept and index record passive input arming, finite frames/events/time, productive metadata/counter/slot phases and headless proof without GPU or actual MIL acceptance. Renderer behavior is preserved.


## 2026-11-03 – Integration review of stable-output Unlock retry

The existing SilkToolkit concept adds post-decrement Unlock exception accounting and compiled transport
phase metadata. Two red regressions become green, including the shipped WPF Changed-callback boundary;
18 stable-output cases pass under .NET 11 RC3. No native window, GPU or MIL visibility acceptance.

## 2026-11-02 - Integrate published reconstruction into silk-toolkit

- Fast-forward the target to published rebuild344317ff1, retaining both WPF/renderer and newer Helix fixes.
- Solution build succeeds; standard tests pass984 and fail5. All five failures reproduce at the identical
  assertions on previous target9e5b08091; no product/tests are changed to conceal existing failures.
- Preserve the consumer submodule pin. Details and exact evidence are recorded in
  [Silk test strategy](/testing/silk-tests.md#rebuild-integration-into-silk-toolkit-2026-11-02).
