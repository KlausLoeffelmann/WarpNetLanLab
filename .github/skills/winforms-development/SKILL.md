---
name: winforms-development
description: >-
  Use as the broad guide for creating or maintaining .NET WinForms
  applications and control libraries, including solution and project setup,
  Forms and UserControls, Designer-compatible organization, modern C#/VB
  conventions, and modernization of legacy WinForms or VB6 applications. Use
  the dedicated designer-code, databinding, MVVM, rendering, or high-DPI layout
  skills for those specialized concerns.
---

# WinForms development

Use this guide to establish or modernize a WinForms project. Preserve its
existing target, startup, deployment and Designer contract unless the task
explicitly changes them. APIs, language features and tooling must follow the
project that compiles the code, not the newest available SDK.

## Project and startup

1. Inventory the project format, target framework, Windows API requirements,
   language, startup owner, Designer support, DPI mode, and deployment vehicle.
2. For a new SDK-style app, enable `UseWindowsForms` and choose a supported
   `net*-windows` target. Specify a Windows SDK version only when the API
   surface requires it. Establish PerMonitorV2 awareness before window creation.
3. SDK C# uses `ApplicationConfiguration.Initialize()` and one message loop.
   Classic VB with the Application Framework configures defaults in its existing
   `MyApplication` partial, not a new `Program.vb`. WARP-hosted apps use their
   builder instead of starting a second loop. See [startup examples](references/project-setup.md).
4. Use the project's existing dependencies, and verify target-specific API
   gates with [winforms-net11-apis](../winforms-net11-apis/SKILL.md) as needed.
   Framework/package upgrades are a separate decision, not a migration checklist item.

## Implementation routes

| Task | Owning guidance |
|---|---|
| Form, UserControl, modal, Designer round-trip | [Designer code](../winforms-designer-code/SKILL.md) |
| Adaptive layout, font/DPI, or scrollable modal | [High-DPI layout](../winforms-high-dpi-fluent-layout/SKILL.md) |
| Settings navigation, draft, pickers and Apply | [Options dialogs](../winforms-options-dialog/SKILL.md) |
| Task usability, safe command context and remembered geometry | [Ergonomics](../winforms-ergonomic-usability-principles/SKILL.md) |
| BindingSource, BindingList or validation | [Data binding](../winforms-databinding/SKILL.md); use [MVVM](../winforms-mvvm/SKILL.md) only when requested |
| UI-thread dispatch or async display | [Async APIs](../winforms-async-apis/SKILL.md) |
| Owner-draw, dark-mode colors or buffering | [Rendering](../winforms-rendering/SKILL.md) |
| WARP hosting, dependency selection, or WARP controls | `warp-api-decision-guide` |
| Installation vehicle, then Store identity and signing | [Setup](../winforms-setup-and-deployment/SKILL.md), then [Store packaging](../winforms-store-packaging/SKILL.md) |

## Keep application logic separate

- A Form or UserControl has a parameterless design-time constructor and a
  Designer partial; initialize its static UI there. Runtime constructors chain
  to it. Keep binding and service resolution outside generated serialization.
- Async work that touches controls returns to the UI thread; understand which
  overload is awaited. Catch and report expected failures at the async event
  boundary. The global exception hooks are a last resort, not recovery logic.
- Use theme-sensitive system colors and renderer contracts rather than painting
  the entire form with fixed dark colors. Test High Contrast as well as both
  light and dark themes where custom rendering is involved.
- See [regular-code conventions and migration](references/conventions.md) for
  modern C#/VB, reference stability, and staged migration of legacy projects.

## Validation

Build the real target without changing packages, round-trip changed surfaces in
the Designer when available, then test keyboard, font/DPI and overflow. Verify
startup, native interop and packaging separately when the change touches them.
