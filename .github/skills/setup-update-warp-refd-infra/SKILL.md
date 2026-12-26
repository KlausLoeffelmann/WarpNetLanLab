---
name: setup-update-warp-refd-infra
description: >-
  Sets up, updates, refactors or validates the MSBuild infrastructure of an app
  repository that consumes the WARP-Toolkit (WarpToolkit.*): a dedicated WARP
  source clone in ..\git-refs\<Repo>\WARP created by Initialize-WarpSource.cmd
  (with dotnetup .NET SDK bootstrap), a {Solution}.Dev.slnx (WARP project
  references) / {Solution}.slnx (WARP NuGet packages) pair, Directory.Build.props
  mode switching, a root build.cmd/build.ps1 (Debug, Release, clean, test,
  publish to a folder, MSIX) and MSIX/Store packaging. Use when creating such a
  repo, migrating a repo that references ..\WARP sources directly, updating the
  scripts to the current template, or checking a repo against the standard.
metadata:
  reference-implementation: "KlausLoeffelmannOrg/WarpEditor (eng\\build.settings.psd1, build.ps1, src\\WarpEditor\\Initialize-WarpSource.ps1, src\\WarpEditor\\Packaging)"
  validator: "scripts/Test-WarpRefdInfra.ps1"
---

# Set up / update WARP-referenced app infrastructure

An app repository consumes WARP in exactly two ways, selected per build:

| Mode | Solution | WARP comes from |
|---|---|---|
| **source** | `{Solution}.Dev.slnx` | Project references into the **repository-dedicated** clone `<parent>\git-refs\<RepoName>\WARP` |
| **packages** | `{Solution}.slnx` | `WarpToolkit.*` NuGet packages, newest version from the sources in `nuget.config` (pin for releases) |

A `.Dev` solution name is recognized case-insensitively and **requires WARP
project references exclusively**, including transitive WARP dependencies. The
app's restore/build guard rejects `UsePackageDependency=true`, direct
`WarpToolkit.*` package references in source mode and missing source projects.
The validator also checks the separately owned WARP project graph and restored
assets for transitive packages. A Dev solution must never silently fall back to
packages when the clone is missing. Other third-party dependencies may still use
NuGet. Explicit mode selection remains available for direct project builds and
the package solution.

### Primary mode: source

**Source mode is the primary development and validation mode.** Day-to-day
builds, tests and feature work target `{Solution}.Dev.slnx` against the
dedicated WARP clone (`build.cmd`, `build.cmd -test`; `-source` forces it).
Package mode is a secondary consumption/release check.

- Changes that span the app and WARP are made and validated together in source
  mode. Their completion does not depend on published packages.
- Before merging, the WARP changes the app needs must be reachable from the
  recorded `WarpSourceBranch` (commit/push them to that branch, or merge them
  into it), so that `Initialize-WarpSource.cmd` reproduces a working checkout.
  Never point `WarpRoot` at an unrelated dirty checkout as a substitute.
- Run `build.cmd -packages` only when the task touches package references,
  `{Solution}.slnx`, packaging/MSIX, publishing or release readiness. A
  missing `WarpToolkit.*` package (NU1101) or a feed lagging behind the clone
  is then a reportable package-mode gap, **not** a blocker for source-mode work.

Every consuming app and test project must inherit the mode props and guard
(including tests outside the app directory). MSBuild uses the nearest
`Directory.Build.props` and `Directory.Build.targets`; explicitly import the
parent files where nested files would otherwise hide them.

The dedicated clone is an **independent full clone** (not a submodule, not a
worktree of a shared `..\WARP`), on the branch the app needs
(`WarpSourceBranch`, often an `integration/<repo>` branch). Each app evolves its
WARP checkout without disturbing other repos. Nothing about it is stored in git
metadata; `Directory.Build.props` declares URL/branch, and
`Initialize-WarpSource.cmd` materializes it.

Target layout (`D:\git` = any parent folder):

```
D:\git\<Repo>\
  build.cmd, build.ps1                 generic build driver (templates\build.*)
  nuget.config                         package sources (+ WarpToolkit.* source mapping)
  eng\build.settings.psd1              the ONLY repo-specific input of both scripts
  src\<App>\
    Directory.Build.props/.targets     mode selection, WarpRoot, per-mode bin/obj
    <App>.Dev.slnx / <App>.slnx        solution pair
    Initialize-WarpSource.cmd/.ps1     dotnetup + SDKs + dedicated clone
    <AppProject>\<App>.csproj          @(WarpSourceProject) / PackageReference switch
    Packaging\                         MSIX pipeline (Build-Package.ps1, manifest template, config)
D:\git\git-refs\<Repo>\WARP\           dedicated WARP clone
```

## Templates and tokens

`assets/templates/` mirrors the layout. Replace tokens case-sensitively:

| Token | Meaning | WarpEditor value |
|---|---|---|
| `__REPO__` | Repository folder name (= git-refs subfolder) | `WarpEditor` |
| `__APP__` | App/assembly name (exe, slnx base, package file names) | `WinFormsPads` |
| `__app__` | Lower-case app name (file-type association ids) | `winformspads` |
| `__APPPROJECTDIR__` | Folder of the app project below `src\<App>` | `WarpEditor` |

`build.ps1`, `build.cmd`, `Initialize-WarpSource.ps1/.cmd` are generic: copy
them unchanged and configure through `eng\build.settings.psd1`. Packaging
scripts need the token replacement plus the review in
[references/msix-packaging.md](references/msix-packaging.md).

## Workflow A: new repository

1. Copy `assets/templates/**` into the repo, rename `__APP__`/`__APPPROJECTDIR__`
   paths, replace tokens. Set `WarpSourceBranch` in `Directory.Build.props`.
   Adjust the `'..', '..', '..'` depth so it reaches the folder containing the repo.
2. Paste `WarpReferences.csproj.snippet.xml` into every app/test project directly
   consuming WARP; list the same WARP ids in the source and package ItemGroups.
   TFM must be at least `net10.0-windows10.0.22000.0`.
3. Fill `<App>.Dev.slnx` with the **complete evaluated project-reference
   closure** for all used configurations, platforms and target frameworks. Include
   transitive WARP, analyzer, generator and code-fix projects, even when
   `ReferenceOutputAssembly=false`, with WARP paths via
   `..\..\..\git-refs\<Repo>\WARP\src\...`. `<App>.slnx` lists no WARP projects.
4. Run `src\<App>\Initialize-WarpSource.cmd`, then `build.cmd -source -restore`,
   `build.cmd -source`, `build.cmd -test`, `build.cmd -packages`, `build.cmd -msixValidate`.
5. Run the validator (below) until it reports 0 failures. Verify a Dev build or
   restore with `-p:UsePackageDependency=true` fails, and package mode remains
   available through the normal solution.

## Workflow B: refactor a repo that references WARP sources directly

Typical symptoms: `.Dev.slnx` or csproj paths `..\WARP\src\...` / `..\warp\...`,
hard-coded `<ProjectReference Include="..\..\WARP\...">`, a shared worktree,
no build driver. Follow [references/refactor-existing-repo.md](references/refactor-existing-repo.md);
summary:

1. Run the validator to get the gap list (keeps working when settings are missing).
2. Create `eng\build.settings.psd1`, copy `Initialize-WarpSource.cmd/.ps1`, run it
   (creates `..\git-refs\<Repo>\WARP`, hardlink-seeded from `..\WARP` when present).
3. Convert `Directory.Build.props` and merge the `Directory.Build.targets` guard:
   introduce `WarpRefsRoot`, URL/branch, strict Dev mode and per-mode `bin\`/`obj\`.
   Keep an explicit `-p:WarpRoot=` override working: global properties cannot be
   rewritten, so WARP paths use the normalized `$(WarpSourceRoot)` (trailing separator).
4. Replace hard-coded WARP references with `@(WarpSourceProject)` + conditioned
   `PackageReference` (same package ids, `$(WarpToolkitVersion)`).
5. Rewrite `/WARP/` paths in `.Dev.slnx` to the git-refs clone; include the full
   evaluated project closure and strip WARP from `.slnx`. Add `nuget.config`.
6. Add `build.cmd/.ps1` (Debug, Release, publish `-output`, `-msix`); delete
   ad-hoc build scripts they replace only after checking nobody else calls them.
7. Add MSIX packaging if the repo ships an app; otherwise remove `PackageScript`
   from settings and accept the `msix` FAIL only after confirming with the owner.
8. Verify: `build.cmd -clean -build`, `-test`, `-c r -publish -output <dir>`,
   `-packages -restore`, `-msixValidate`, validator.

## Workflow C: update an already-converted repo

Diff the repo's generic scripts against `assets/templates` (`build.ps1`,
`build.cmd`, `Initialize-WarpSource.*`) and copy newer versions over; they hold
no repo data. Never overwrite `eng\build.settings.psd1`, `Directory.Build.props`,
`Directory.Build.targets`, the slnx pair or `Packaging\PackageConfig.json` —
merge the Dev-mode guard, project closure and new keys by hand.
Then rerun the validator. To move the clone to a newer WARP:
`git -C ..\git-refs\<Repo>\WARP pull` (or merge the needed feature branches into
its integration branch) and rebuild with `build.cmd -clean -build`.

## Build driver contract (`build.cmd` / `build.ps1`)

| Command | Effect |
|---|---|
| `build` | restore + build Debug in the mode `Directory.Build.props` selects |
| `build -c r` | Release (`-c d|debug|r|release`) |
| `build -source` / `-packages` | force `.Dev.slnx` + `UsePackageDependency=false` / `.slnx` + `true` |
| `build -clean [-build]` | `dotnet clean`, then purge repo-internal bin/obj (never follows reparse points, never touches the clone) |
| `build -test` | `dotnet test` for `IsTestProject` projects, `dotnet run --no-build` for console checkers |
| `build -publish [-c r] [-platform x64\|arm64\|all] [-output dir]` | self-contained publish to `<dir>\<Configuration>\win-<arch>` (default `artifacts\publish`) |
| `build -msix [-channel Development\|Store\|Download] [-version 1.2.3.0] [-certificateThumbprint t] [-output dir]` | create/update the MSIX bundle via `PackageScript` |
| `build -msixValidate` | packaging preflight only |
| `-restore`, `-noRestore`, `-noBuild`, `-ci`, `-help` | as in WARP's own `eng\Build.ps1` |

Deliberately absent (library-only, see `D:\git\WARP\eng\Build.ps1`): `-pack`,
`-templates`, docs, `-publishPages`. Binlogs go to `artifacts\logs`.

## eng\build.settings.psd1

| Key | Required | Use |
|---|---|---|
| `SourceSolution` / `PackageSolution` | yes | the slnx pair |
| `AppProject` | yes | publish target; evaluated for `WarpRefsRoot`, URL, branch, default mode |
| `TestProjects` | no | `-test` |
| `PublishProps` | no | `CustomAfterMicrosoftCommonProps` for RID publishes (lock-file isolation) |
| `PackageScript` | for MSIX | `-msix` / `-msixValidate` |
| `WarpRefsRootProperty` | no | default `WarpRefsRoot`; legacy names (e.g. `WarpEditorRefsRoot`) allowed |
| `DotNetChannels` | no | SDK channels ensured by the init script (default `10.0`,`11.0`) |

SDK bootstrap details (dotnetup, PATH, `-SkipDotNetSetup`):
[references/dotnet-sdk-bootstrap.md](references/dotnet-sdk-bootstrap.md).

## Validation

```
pwsh -NoProfile -File <skill>\scripts\Test-WarpRefdInfra.ps1 -RepositoryRoot D:\git\<Repo> [-Json]
```

Read-only; exit 1 on any FAIL. It evaluates every Dev solution project with
MSBuild for Debug/Release, the default platform and each declared target framework
without building or restoring. Check additional configurations or platforms
separately when project references depend on them. It fails on missing listed or
referenced projects, unlinked `WarpSourceProject` items, WARP package references
in the evaluated project graph, and a missing template guard above the app project.
It also checks existing restore assets for the app and WARP projects for transitive
WARP packages. Assets can be stale or missing; missing assets are a WARN, not proof
of a clean restore. Run `build.cmd -source -restore` and rerun it.

For other configurations or platforms, evaluate each project and compare its
references with the solution; repeat for each relevant target framework:

```powershell
dotnet msbuild .\path\project.csproj -nodeReuse:false -tl:on `
  -p:SolutionName=Example.Dev -p:Configuration=Release -p:Platform=x64 `
  -p:TargetFramework=net11.0-windows10.0.22000.0 `
  -getProperty:UsePackageDependency -getItem:WarpSourceProject,ProjectReference,PackageReference
```

Other checks cover settings; solution pairing and WARP clone paths; package
solution isolation; `Directory.Build.props` mode, version, URL/branch and
per-mode output; the init scripts, build driver, NuGet sources, MSIX files and
independent clone. WARN items are acceptable when deliberate (e.g. a pinned
release version or unapproved MSIX identities). FAIL items are not.

When changing this skill's validator or templates, run the focused regression
suite with Pester: `Invoke-Pester -Script <skill>\tests\Test-WarpRefdInfra.Tests.ps1`.

## Pitfalls

- `dotnet msbuild -getProperty` keeps MSBuild nodes alive that lock SDK files —
  always `-nodeReuse:false` in scripts.
- `cmd /c build.cmd` from PowerShell needs `.\build.cmd` (cmd does not search the
  PowerShell location the same way).
- Switching modes without per-mode `obj\` corrupts `project.assets.json`; keep
  `obj\source` / `obj\packages`.
- CS0006 missing metadata DLLs do not establish that NuGet was used: inspect the
  evaluated graph and source restore assets, then investigate the first upstream
  build failure and solution project/configuration mappings.
- A direct project build may have no `SolutionName`; specify
  `-p:UsePackageDependency=false` when it must use WARP source.
- Package mode fails with NU1101 until every referenced `WarpToolkit.*` package is
  published to a configured source — list missing ones instead of adding source hacks.
  This does not block source-mode development (see *Primary mode: source*).
- Floating `*-*` makes package builds non-reproducible. Store/Download builds pin
  `-p:WarpToolkitVersion=` or build in source mode against a recorded WARP revision.
- MSIX/Store requirements: [references/msix-packaging.md](references/msix-packaging.md).
