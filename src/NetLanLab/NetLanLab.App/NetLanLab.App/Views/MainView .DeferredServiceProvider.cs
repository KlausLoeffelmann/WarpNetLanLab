namespace NetLanLab.App.Views;

partial class MainView
{
    private readonly IServiceProvider _serviceProvider;
    private System.ComponentModel.IContainer components = null;

    object IServiceProvider.GetService(Type serviceType)
    {
        ArgumentNullException.ThrowIfNull(serviceType);

        return _serviceProvider.GetService(serviceType)
            ?? throw new InvalidOperationException(
                $"Service of type '{serviceType.Name}' is not registered.");
    }

    /// <summary>
    ///  Defers service resolution until a Designer-created component requests it.
    /// </summary>
    private sealed class DeferredServiceProvider(IServiceProvider serviceProvider) : IServiceProvider
    {
        private readonly Func<IServiceProvider> _serviceProviderFactory = () => serviceProvider;

        public object GetService(Type serviceType) 
            => _serviceProviderFactory().GetService(serviceType)
                ?? throw new InvalidOperationException(
                    $"Service of type '{serviceType.Name}' is not registered.");
    }
}
