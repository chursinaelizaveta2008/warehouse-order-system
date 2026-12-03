using Microsoft.Extensions.DependencyInjection;
using Warehouse.Maui.Infrastructure;
using Warehouse.Maui.Pages;

namespace Warehouse.Maui;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        // Страницы вкладок тоже создаются через DI, чтобы получить общие данные.
        MainTabBar.Items.Add(CreateTab("Склад", "tab_warehouse.png", "WarehousePage",
            () => services.GetRequiredService<WarehousePage>()));
        MainTabBar.Items.Add(CreateTab("Заказы", "tab_orders.png", "OrdersPage",
            () => services.GetRequiredService<OrdersPage>()));
        MainTabBar.Items.Add(CreateTab("Отчёты", "tab_reports.png", "ReportsPage",
            () => services.GetRequiredService<ReportsPage>()));
        MainTabBar.Items.Add(CreateTab("Настройки", "tab_settings.png", "SettingsPage",
            () => services.GetRequiredService<SettingsPage>()));

        // Маршруты форм и подробностей также должны получать зависимости из DI.
        Routing.RegisterRoute(
            nameof(AddProductPage),
            new ServiceRouteFactory(
                services => services.GetRequiredService<AddProductPage>()
            )
        );
        
        Routing.RegisterRoute(
            nameof(CreateOrderPage),
            new ServiceRouteFactory(
                services => services.GetRequiredService<CreateOrderPage>()
            )
        );

        Routing.RegisterRoute(
            nameof(OrderDetailPage),
            new ServiceRouteFactory(
                services => services.GetRequiredService<OrderDetailPage>()
            )
        );
    }

    private static ShellContent CreateTab(
        string title,
        string icon,
        string route,
        Func<Page> pageFactory)
    {
        return new ShellContent
        {
            Title = title,
            Icon = icon,
            Route = route,
            ContentTemplate = new DataTemplate(pageFactory)
        };
    }
}