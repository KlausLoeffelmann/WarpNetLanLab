# WARP dependency and namespace lookup

1. Determine whether the selected solution uses WARP project references or NuGet.
2. For source references, inspect the referenced checkout. For packages, check
   the projects and central package management, then confirm resolved assets
   and public members through metadata or Object Browser.
3. Keep the consuming solution's dependency selection. For new projects,
   follow the user's requirement or the solution's existing dependency policy.
4. Verify exact member signatures and target-framework support before writing
   code. If an API is missing, use a compatible alternative or treat an
   upgrade as a separately scoped change.

## Package ↔ namespace map

| Package | Key namespaces |
|---|---|
| `WarpToolkit.WinForms` | `WarpToolkit.WinForms` (FluentMessageBox), `.Containers` (FluentTabControl, AutoView factories), `.Containers.Adorners`, `.Containers.Wizard`, `.Controls`, `.Grid`, `.Symbols` (FontSymbol, FluentSymbols, SymbolTreeNode, ApplySymbols/ToIcon helpers), `.ToolStrips` (SymbolToolStrip/MenuStrip/StatusStrip + Symbol* items), `.Experimental.Binding`, `WinForms.PowerTools.Controls` (TransparentPanel) |
| `WarpToolkit.WinForms.Extensions` | `WarpToolkit.WinForms.Extensions.UI` (ConfigureItem, ShowDialogAsync, UI settings helpers), `.Extensions.AutoView` |
| `WarpToolkit.WinForms.Specialized` | ConsoleControl, HexAsciiDumper, FilenameDisambiguator, WarpDataGridView |
| `WarpToolkit.WinForms.AppServices` | `Microsoft.Extensions.WinForms` (WinFormsApplication/Builder), `WarpToolkit.WinForms.AppServices` (EnvironmentVariableKeyService), `.ServiceExtensions` |
| `WarpToolkit.Desktop.AppServices` | IDialogService, IModalDialogResult<T>, ISyncContextService, IWinFormsAppExceptionService, ViewModelBase |
| `WarpToolkit.Desktop.AI` | WellKnownAIProviders, `.Parser` (PromptBuilder, ReturnTokenParser), `.ChatHistory` (ObservableChatHistory), `.ChatClients` (AddWarpChatClientFactory, AddApiProviderKeyManager) |
| `WarpToolkit.Microsoft.Extensions.AI` | `.Templates` ([AITemplate], [AITemplateSegment]), [AIGenerated], IAIModelInfo |
| `WarpToolkit.WinForms.AI` | AIChatClientComponent |
| `WarpToolkit.WinForms.Chat` | ChatView, ChatRendererControl, ChatProcessor |
| `WarpToolkit.WinForms.DirectX` | D2DForm, D2DControl, D2DPanel, visuals |
| `WarpToolkit.WinForms.Github` | `.Services` (AddGitServices, AddGitHubGcmClientServiceFactory) |
| `WarpToolkit.Windows.Spelling` | spelling providers (project reference in-repo) |
| `WarpToolkit.Desktop.Roslyn` | VB→C# conversion library (no dedicated skill in this set) |
