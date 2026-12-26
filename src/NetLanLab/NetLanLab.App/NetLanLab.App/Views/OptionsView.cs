namespace NetLanLab.App.Views
{
    /// <summary>Provides the options view for the application.</summary>
    /// <remarks>Keep custom members in this partial, not the Designer partial (WFO3001).</remarks>
    public partial class OptionsView : Form, IServiceProvider
    {
        /// <summary>
        ///  Initializes a new instance of the <see cref="OptionsView"/> class.
        /// </summary>
        public OptionsView()
        {
            InitializeComponent();
        }

        /// <summary>
        ///  Initializes a new instance of the <see cref="OptionsView"/> class.
        /// </summary>
        /// <param name="serviceProvider">The application service provider.</param>
        public OptionsView(IServiceProvider serviceProvider)
            : this()
        {
            ArgumentNullException.ThrowIfNull(serviceProvider);

            _serviceProvider = new DeferredServiceProvider(serviceProvider);
        }
    }
}
