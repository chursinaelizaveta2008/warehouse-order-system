using Warehouse.Maui.Models;
using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

public partial class OrdersPage : ContentPage
{
    public OrdersPage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        // ObservableCollection: новые заказы и смена статусов обновляются на экране сами.
        OrdersList.ItemsSource = warehouse.Orders;
    }

    private async void OnCreateOrder(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(CreateOrderPage));

    private async void OnOrderTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: Order order }) return;

        await Shell.Current.GoToAsync(nameof(OrderDetailPage),
            new ShellNavigationQueryParameters { { "Order", order } });
    }
}
