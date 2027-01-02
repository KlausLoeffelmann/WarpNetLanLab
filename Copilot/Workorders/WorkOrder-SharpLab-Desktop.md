# Work Order: SharpLab Desktop

Build a WinForms desktop version of [SharpLab](https://github.com/ashmind/SharpLab). The user types C# or Visual Basic on the left and sees what the compiler makes of it on the right: lowered C#, IL, JIT assembly, the syntax tree, or the output of running the code.

The editors come from the WARP library. The compile, decompile and run logic comes from SharpLab. Your job is to bring the two together in a clean, local application, without a web server.

## 1. Inputs

| Input | Location |
|---|---|
| SharpLab source, including submodules | `{{SHARPLAB_PATH}}`, commit `d7d0ee168ef05dd30e7a3f08307f3c30bbaf8168`. **Read-only.** |
| WARP packages | `{{WARP_PACKAGES}}`, version `{{WARP_VERSION}}`. The code editor is `{{WARP_CODE_EDITOR_TYPE}}`. |
| WARP documentation or sample | `{{WARP_DOCS_PATH}}` |
| Your repository | `{{TARGET_REPO_PATH}}`. All your work goes here. |

`source/NetFramework` in the SharpLab repository is the older .NET Framework branch. It is not part of this task. `source/Server`, `source/Runtime` and `source/Container` are.

## 2. What to build

### 2.1 Features

**Source languages:** C# and Visual Basic.

| Target | C# source | VB source | Notes |
|---|---|---|---|
| C# | yes | yes | Lowered C#, as SharpLab shows it |
| IL | yes | yes | |
| JIT Asm | yes | yes | x64 is required |
| AST | yes | yes | A tree view in the app |
| Verify | yes | yes | Compiles and reports diagnostics only |
| Run | yes | yes | Console output, exceptions, and `Inspect` output as readable text |

**In the app:**

- Source editor and result view side by side, with a movable splitter.
- Selectors for source language, target, and Debug/Release.
- The result updates automatically after the user stops typing. A newer edit cancels work that is still running for an older one, and an outdated result never replaces a newer one.
- Compiler errors and warnings appear in a list. Activating an entry moves the caret to its position in the source.
- Light and dark mode, and correct scaling on high-DPI displays.
- Source text, language, target and optimization setting are restored on the next start.

**Additional Features:**

- The existing WebApp does not reference the WinForms-runtime for code which the user wants to use and analyze. 
  The new Desktop-App version should allow to reference all the WinForms .NET runtime libraries.
- The User should be able to chose the .NET TFM from .NET 6+ on.

### 2.2 Headless entry point

Provide a console executable, `SharpLabDesktop.Cli`, which uses the same engine as the app:

```
SharpLabDesktop.Cli --lang <cs|vb> --target <cs|il|asm|ast|verify|run> [--optimize <debug|release>] <file>
```

- `--optimize` defaults to `release`, which is also what SharpLab's decompilation tests use.
- The result goes to stdout and nothing else does. Diagnostics go to stderr. Both are UTF-8.
- `ast` writes the same JSON structure that SharpLab produces.
- Exit codes: `0` success, `1` the source has compile errors, `2` invalid arguments or an unsupported request, `3` the user's code threw an exception or was stopped.

### 2.3 Out of scope

Do not build these, even if the code for them is easy to bring over:

- F# and IL as source languages
- The Explain target, the Run IL target, execution flow arrows, and graphical views of `Inspect` memory output
- Switching between Roslyn branches, gists, sharing links, and result caching
- Azure, GitHub, telemetry and feature-flag integration
- A web server or an embedded browser, in any form
- Installers, CI pipelines, and changes to SharpLab or WARP

## 3. Constraints

1. **Syntax coloring for C# and VB comes from Roslyn, through the WARP editor.** Do not write your own tokenizer, keyword list or regex-based coloring. This also applies to lowered C# in the result view. 
However: IL and JIT assembly should have at least some minimal Syntax coloring and should properly formatted.

2. **SharpLab's behavior is the reference.** Its output reflects deliberate choices about decompiler settings, ordering, formatting and compiler options. Producing *some* valid C# or IL is not enough. It has to be what SharpLab shows for the same input and compiler version.
3. **User code never runs inside the UI process.** That covers Run, and it also covers any step that loads the user's compiled assembly for execution or JIT compilation. An endless loop, a stack overflow or `Environment.Exit` in user code must leave the app running and usable. Stop user code after 10 seconds.
4. **The UI thread stays responsive** while compiling, decompiling and running.

5. **The new, ported engine does not reference WinForms or WARP.** The app and the CLI are both thin layers on top of it.
   The solution frame has already been setup in an MVVM-style for a separation of concern - but the decision to use real MVVM or a Service-oriented approach (or something else) is up to you, as long as the engine is kept free from specific UI- or OS dependency, so it can be reused later with different UI-stacks, if required.

6. **Forms and UserControls open in the WinForms Designer.** Keep `InitializeComponent` in the form the Designer generates.

7. **Target framework:** `{{TFM}}`. Nullable reference types are enabled, and the build has no warnings in code you wrote. Not that the WinForms Designer code-behind code of Forms and UserControls is the only exception from that, as it does NEVER use NRTs to remain compatible with the WinForms Designer. 

8. **License:** SharpLab is under the BSD 2-Clause license. Keep its copyright notice and license text with the code you take over, and check the licenses of any submodule code you use.

## 4. Reusing SharpLab's code

A large part of what you need already exists in SharpLab and has been tested over years. Reuse it. Do not retype it, and do not rebuild it from your own understanding of what it does.

The code was written for a web server, so some of it will not fit as it is. How you bridge that is your decision. You are free to write your own tools for the job, for example small command-line tools based on Roslyn that analyze dependencies, or that select, move and adapt source files. Referencing or linking existing projects and files may also be reasonable.

Before you start moving code, look at what depends on what, and choose an approach that keeps the number of hand-edited lines small. If you write tools, keep them in `tools/` so that the transfer can be repeated.

## 5. Working method

This is an unattended run, so there is nobody to answer questions. When something is unclear, take the simplest reading that fits this document, record it in `docs/decisions.md`, and continue.

Work in this order, and commit after each stage. Each stage has to build and pass its tests before the next one starts. A smaller set of stages that work is worth more than all of them half done.

1. **Engine and CLI:** C#, IL, AST and Verify, for both languages
2. **App:** editors, result view, diagnostics and live update, on top of stage 1
3. **JIT Asm**
4. **Run**

Do not add features, infrastructure or validation systems that this document does not ask for. If you think something is missing, write it down in `docs/decisions.md` instead of building it.

## 6. Acceptance criteria

- [ ] A clean clone builds with a single `dotnet build`.
- [ ] `dotnet test` passes. The tests cover every target in section 2.1 for both C# and VB.
- [ ] The CLI reproduces the expected output of SharpLab's own C# and VB fixtures in `source/Tests/Decompilation/TestCode`, for the targets in scope. Each file contains the source, followed by the expected result in a trailing comment. Compare them under the same normalization rules that SharpLab's tests use.
- [ ] Every fixture that differs is listed in `docs/decisions.md` with its cause, such as a different compiler or runtime version. **Never change an expected result to make a test pass.**
- [ ] An endless loop, a stack overflow and `Environment.Exit(1)` under Run each leave the app usable, and the next run works.
- [ ] Code with static constructors or module initializers is refused for JIT Asm with a clear message, as in SharpLab.
- [ ] No web server, telemetry or Azure package is among the dependencies of the engine, the CLI or the app.

## 7. Deliverables

- The solution with engine, CLI, app and tests
- `docs/reuse.md`: for each part of SharpLab you took over, where it came from, where it is now, and whether it is unchanged, adapted or newly written. Add one paragraph on the approach you chose and why.
- `docs/decisions.md`: assumptions, differing fixtures, known gaps, and anything you could not verify. Say plainly what you did not test. In particular, do not claim that the UI works if you were not able to start it.
