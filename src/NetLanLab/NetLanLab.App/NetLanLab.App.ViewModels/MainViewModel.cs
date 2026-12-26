using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using WarpToolkit.Desktop.AppServices;

namespace NetLanLab.App.ViewModels;

/// <summary>
///  Provides presentation state and commands for the main view.
/// </summary>
public partial class MainViewModel : ObservableObject, IDisposable
{
    private readonly SynchronizationContext _synchronizationContext;
    private readonly IServiceProvider _serviceProvider;
    private readonly IDialogService _dialogService;
    private readonly Timer _timer;
    private int _isDisposed;

    /// <summary>
    ///  Initializes a new instance of the <see cref="MainViewModel"/> class.
    /// </summary>
    /// <param name="serviceProvider">The application service provider.</param>
    /// <param name="synchronizationContext">
    ///  The UI synchronization context used to publish observable updates.
    /// </param>
    public MainViewModel(
        IServiceProvider serviceProvider,
        SynchronizationContext synchronizationContext)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(synchronizationContext);

        _synchronizationContext = synchronizationContext;
        _serviceProvider = serviceProvider;
        _dialogService = _serviceProvider.GetRequiredService<IDialogService>();

        _timer = new Timer(
            UpdateDateAndTime,
            null,
            TimeSpan.Zero,
            TimeSpan.FromSeconds(1));
    }

    private void UpdateDateAndTime(object? state)
    {
        if (Volatile.Read(ref _isDisposed) != 0)
        {
            return;
        }

        _synchronizationContext.Post(
            static viewModel =>
            {
                var mainViewModel = (MainViewModel)viewModel!;

                if (Volatile.Read(ref mainViewModel._isDisposed) == 0)
                {
                    DateTime now = DateTime.Now;
                    mainViewModel.DateAndTime = $"{now:g}";
                }
            },
            this);
    }

    [ObservableProperty]
    private string _statusInfo = "Ready";

    [ObservableProperty]
    private string _title = "Classic MVVM WinForms App";

    [ObservableProperty]
    private string _dateAndTime = $"{DateTime.Now:g}";

    [RelayCommand]
    private void TopLevelMenuCommand(string commandParameter)
    {
        // Handle file command logic here
        StatusInfo = $"You engaged the {commandParameter} command.";
    }

    [RelayCommand]
    private async Task ShowOptionsAsync()
    {
        // Resolve the OptionsViewModel
        OptionsViewModel optionsViewModel = _serviceProvider.GetRequiredService<OptionsViewModel>();

        // Show the Options dialog
        IModalDialogResult<OptionsViewModel> modalDialogResult =
            await _dialogService.ShowDialogAsync(optionsViewModel);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _isDisposed, 1) != 0)
        {
            return;
        }

        _timer.Dispose();
        GC.SuppressFinalize(this);
    }
}
