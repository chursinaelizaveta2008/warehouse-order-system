namespace Warehouse.Maui;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // AppShell также создаётся контейнером DI, а не через new AppShell().
        return new Window(_services.GetRequiredService<AppShell>());
    }
}
