using Microsoft.Extensions.DependencyInjection;
using NetLanLab.App.ViewModels;
using WarpToolkit.ComponentModel;
using WarpToolkit.WinForms.Extensions.UI;

namespace NetLanLab.App.Views;

/// <summary>
///  Represents the main window of the application.
/// </summary>
/// <remarks>Keep custom members in this partial, not the Designer partial (WFO3001).</remarks>
public partial class MainView : Form, IServiceProvider
{
    private readonly IUserSettingsService _userSettingsService = null!;

    private static readonly string SettingsKey_MainFormBounds
        = nameof(SettingsKey_MainFormBounds);

    /// <summary>
    ///  Initializes a new instance of the <see cref="MainView"/> class.
    /// </summary>
    /// <remarks>
    ///  This parameterless constructor is required by the WinForms Designer and also serves
    ///  as the chaining target for the dependency-injection constructors below.
    /// </remarks>
    public MainView()
    {
        InitializeComponent();
    }

    /// <summary>
    ///  Initializes a new instance of the <see cref="MainView"/> class using the specified service provider.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve application services.</param>
    /// <exception cref="ArgumentNullException"><paramref name="serviceProvider"/> is <see langword="null"/>.</exception>
    /// <remarks>
    ///  Chains to the parameterless constructor first, so <see cref="InitializeComponent"/>-emitted
    ///  components can safely capture <see langword="this"/> as their <see cref="IServiceProvider"/>; the
    ///  service provider field is only assigned afterward, deferring resolution until first use.
    /// </remarks>
    public MainView(IServiceProvider serviceProvider)
        : this()
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        _serviceProvider = new DeferredServiceProvider(serviceProvider);
        _userSettingsService = serviceProvider.GetRequiredService<IUserSettingsService>();
    }

    /// <summary>
    ///  Initializes a new instance of the <see cref="MainView"/> class using the specified service provider
    ///  and assigns <paramref name="mainViewModel"/> as its <see cref="Control.DataContext"/>.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve application services.</param>
    /// <param name="mainViewModel">The view model to bind to this view.</param>
    /// <exception cref="ArgumentNullException"><paramref name="mainViewModel"/> is <see langword="null"/>.</exception>
    public MainView(IServiceProvider serviceProvider, MainViewModel mainViewModel)
        : this(serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(mainViewModel, nameof(mainViewModel));
        DataContext = mainViewModel;
    }

    /// <summary>
    ///  Assigns the <see cref="ToolStripItem.CommandParameter"/> for the top-level menu commands
    ///  before the Designer-generated control collection is created.
    /// </summary>
    /// <returns>The <see cref="Control.ControlCollection"/> for this view.</returns>
    protected override Control.ControlCollection CreateControlsInstance()
    {
        _tsmFile.CommandParameter = "File";
        _tsmTools.CommandParameter = "Tools";
        _tsmHelp.CommandParameter = "Help";

        return base.CreateControlsInstance();
    }

    /// <summary>
    ///  Binds the view model to the Designer-generated binding source and restores the
    ///  previously saved window bounds when the form is loaded.
    /// </summary>
    /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (DataContext is not null)
        {
            mainViewModelBindingSource.DataSource = DataContext;
        }

        Bounds = _userSettingsService.Get(
            key: SettingsKey_MainFormBounds,
            defaultValue: this.CenterToScreen(
                horizontalFillGrade: 70,
                verticalFillGrade: 70));
    }

    /// <summary>
    ///  Persists the current window bounds when the form is closing.
    /// </summary>
    /// <param name="e">A <see cref="FormClosingEventArgs"/> that contains the event data.</param>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);

        _userSettingsService.Set(
            key: SettingsKey_MainFormBounds,
            value: Bounds);

        _userSettingsService.Flush();
    }
}
