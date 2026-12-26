using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.WinForms;
using NetLanLab.App.ViewModels;
using NetLanLab.App.Views;
using WarpToolkit.Microsoft.Extensions.Logging;
using WarpToolkit.WinForms.AppServices.ServiceExtensions;

namespace NetLanLab.App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            WinFormsApplicationBuilder builder = WinFormsApplication.CreateBuilder();

            builder.Services.AddSingleton<SynchronizationContext>(
                _ => new WindowsFormsSynchronizationContext());

            builder.Services.AddWinFormsUserSettingsService();
            builder.Services.AddWinFormsExceptionService();
            builder.Services.AddWinFormsDialogService();
            builder.Logging.UseWinFormsLogging();

            builder.UseStartupForm<MainView>()
                .UseHighDpiMode(HighDpiMode.SystemAware)
                .UseColorMode(SystemColorMode.System)
                .UseTextRenderingV2()
                .UseLegacyVisualStyles()
                .UseFormRevealMode(FormRevealMode.Deferred)
                .UseVisualStylesMode(VisualStylesMode.Net11)
                ;

            RegisterViewModels(builder.Services);
            RegisterViews(builder.Services);

            WinFormsApplication app = builder.Build();
            app.Run();
        }

        private static void RegisterViewModels(IServiceCollection services)
        {
            services.AddTransient<MainViewModel>();
            services.AddTransient<OptionsViewModel>();
        }

        private static void RegisterViews(IServiceCollection services)
        {
            services.AddKeyedTransient<OptionsView>(typeof(OptionsViewModel));
        }
    }
}
