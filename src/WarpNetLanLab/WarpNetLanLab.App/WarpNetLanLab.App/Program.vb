Imports WarpNetLanLab.App.Views

Friend Module Program

    ' #if (UseWarpChatClientFactory)
    Private Const Key_OpenAI_Standard As String = "AI:OpenAI:ApiKey"
    ' #endif

    ''' <summary>
    '''  The main entry point for the application.
    ''' </summary>
    <STAThread>
    Public Sub Main()
        Dim builder As WinFormsApplicationBuilder = WinFormsApplication.CreateBuilder()

        ' #if (UseUserSettings)
        builder.Services.AddWinFormsUserSettingsService()
        ' #endif
        ' #if (UseExceptionService)
        builder.Services.AddWinFormsExceptionService()
        ' #endif
        builder.Services.AddWinFormsDialogService()
        ' #if (UseWarpChatClientFactory)
        builder.Services.AddLocalKeyRetrievalService(Key_OpenAI_Standard)

        Dim keyDefinitionsBasePath As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WarpNetLanLab.App")

        builder.Services.AddApiProviderKeyManager(keyDefinitionsBasePath)
        builder.Services.AddWarpChatClientFactory()
        builder.Services.AddWindowsFormsBlazorWebView()
        ' #endif
        ' #if (UseLogging)
        builder.Logging.UseWinFormsLogging()
        ' #endif

        builder.Services.AddTransient(Of MainViewModel)()
        builder.Services.AddTransient(Of OptionsViewModel)()
        builder.Services.AddKeyedTransient(Of OptionsView)(GetType(OptionsViewModel))

        builder.UseStartupForm(Of MainView)()

        ' #if (ConfigSource == "Json")
        builder.AllowWinFormsJsonAppSettings()
        ' #else
        ' #if (HighDpi == "Unaware")
        builder.UseHighDpiMode(HighDpiMode.DpiUnaware)
        ' #elseif (HighDpi == "PerMonitorV2")
        builder.UseHighDpiMode(HighDpiMode.PerMonitorV2)
        ' #else
        builder.UseHighDpiMode(HighDpiMode.SystemAware)
        ' #endif
        ' #if (DarkMode == "Classic")
        builder.UseColorMode(SystemColorMode.Classic)
        ' #elseif (DarkMode == "DarkMode")
        builder.UseColorMode(SystemColorMode.Dark)
        ' #else
        builder.UseColorMode(SystemColorMode.System)
        ' #endif
        builder.UseTextRenderingV2()
        ' #if (Framework == "net11.0-windows10.0.22000.0")
        ' #if (FormReveal == "Classic")
        builder.UseFormRevealMode(FormRevealMode.Classic)
        ' #else
        builder.UseFormRevealMode(FormRevealMode.Deferred)
        ' #endif
        ' #if (VisualStyles == "Classic")
        builder.UseVisualStylesMode(VisualStylesMode.Classic)
        ' #else
        builder.UseVisualStylesMode(VisualStylesMode.Net11)
        ' #endif
        ' #endif
        ' #endif

        Dim app As WinFormsApplication = builder.Build()
        app.Run()
    End Sub

End Module
