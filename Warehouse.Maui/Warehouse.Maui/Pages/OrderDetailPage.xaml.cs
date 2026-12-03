using Warehouse.Maui.Models;
using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

// Заказ приходит параметром навигации из списка заказов.
[QueryProperty(nameof(Order), "Order")]
public partial class OrderDetailPage : ContentPage
{
    private readonly FakeWarehouse _warehouse;

    public OrderDetailPage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        _warehouse = warehouse;
    }

    public Order? Order
    {
        get => BindingContext as Order;
        set
        {
            BindingContext = value;
            Title = value?.Title ?? "Заказ";
        }
    }

    private async void OnConfirm(object? sender, EventArgs e)
    {
        if (Order is null) return;

        var error = _warehouse.Confirm(Order);
        if (error is not null)
            await DisplayAlert("Нельзя подтвердить", error, "OK");
    }

    private void OnPack(object? sender, EventArgs e)
    {
        if (Order is not null) _warehouse.Pack(Order);
    }

    private void OnDeliver(object? sender, EventArgs e)
    {
        if (Order is not null) _warehouse.Deliver(Order);
    }

    private async void OnCancel(object? sender, EventArgs e)
    {
        if (Order is null) return;

        var ok = await DisplayAlert("Отмена заказа", "Отменить заказ? Резерв товаров будет снят.", "Отменить заказ", "Назад");
        if (ok) _warehouse.Cancel(Order);
    }
}
