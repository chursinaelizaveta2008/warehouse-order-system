using Microsoft.Extensions.Logging;
using Warehouse.Maui.Infrastructure;
using Warehouse.Maui.Pages;
using Warehouse.Maui.Services;

namespace Warehouse.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Один экземпляр хранилища тестовых данных на всё время жизни приложения.
        builder.Services.AddSingleton<FakeWarehouse>();

        // Страницы создаются через DI: их конструкторы получают FakeWarehouse.
        builder.Services.AddTransient<AppShell>();
        builder.Services.AddTransient<WarehousePage>();
        builder.Services.AddTransient<OrdersPage>();
        builder.Services.AddTransient<ReportsPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<AddProductPage>();
        builder.Services.AddTransient<CreateOrderPage>();
        builder.Services.AddTransient<OrderDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}