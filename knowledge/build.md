---
type: Build
title: Build environment
description: Build prerequisites and commands for the current SilkToolkit solution.
resource: ../Source/SilkToolkit.slnx
tags: [build, dotnet, powershell]
timestamp: 2026-07-08T00:00:00+02:00
---

# Requirements

SourceLink.GitHub is pinned to 10.0.403, which restores the corrected Microsoft.Build.Tasks.Git and addresses
[GHSA-23fw-v26w-5fgq](https://github.com/dotnet/sourcelink/security/advisories/GHSA-23fw-v26w-5fgq).
The existing private build assets and renderer APIs are unchanged.

The current dependency alignment also uses ValidSphere 1.0.0, Microsoft.CodeDom 10.0.14 and DXC
1.9.2609.5. The original Fluent assertion APIs are unchanged in the 1.0.0 release. Native shader
readback and consumer validation remain separate from a package restore or successful compilation.

| Requirement | Value |
|-------------|-------|
| Shell | PowerShell 7+ |
| SDK | .NET SDK `11.0.100` or a newer .NET 11 SDK feature band or patch |
| Language version | `latest` from `Source/Directory.Build.props` |
| Solution format | `.slnx` |
| Main solution | `Source/SilkToolkit.slnx` |

# Build

## Rider MCP primary route

Before a build, probe `rider_get_solution_projects` with `rootFolder: "F:/Repositories/helix-toolkit/Source"` and require the SilkToolkit solution context. If the probe succeeds, call `rider_build_solution_start` with `rebuild: false` and poll `rider_build_solution_state` with the returned `sessionId` until it reaches a terminal state. A started build with `buildIsSuccess: false` is a real build failure and must not be hidden by a second backend.

## CLI fallback

Use the `dotnet` command only when the Rider MCP is unavailable or cannot resolve the solution context:

```powershell
dotnet build Source\SilkToolkit.slnx
```

## Notes

The solution, Windows tests, and examples target `net11.0-windows`. The shared `LoggerLib` and its tests target
`net11.0` so portable consumers can build them. The shader build project targets `netstandard2.0` for MSBuild.
Building the Windows projects still requires the Windows DirectX Shader Compiler.

`Source/Directory.Build.props` sets `LangVersion` to `latest`, disables assembly signing, and suppresses several
repository-wide warnings. Rider paths are relative to the solution root. ReSharper paths are absolute and require
`solutionName: "SilkToolkit"` because multiple solutions may be open.

# Related Concepts

* [Current Solution](/architecture/current-solution.md)
* [OKF Specification](/references/okf-spec.md)

# Citations

[1] [global.json](../global.json)
[2] [Source/Directory.Build.props](../Source/Directory.Build.props)
[3] [Repository agent instructions](../AGENTS.md)

## Explicit runtime compiler dependencies

SilkCore and SilkToolkit declare System.CodeDom10.0.9 as restoring PackageReferences. SilkCore also declares
Microsoft.CSharp4.7.0, matching the toolkit's existing version. The previous cache-only HintPaths could compile
only after unrelated restores populated those packages. Current compiled dynamic-surface owners retain the
same APIs; restoring their dependencies does not assert dynamic compilation runtime acceptance.
