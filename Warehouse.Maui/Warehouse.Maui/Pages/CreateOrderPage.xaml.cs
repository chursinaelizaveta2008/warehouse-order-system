using System.Collections.ObjectModel;
using Warehouse.Maui.Models;
using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

public partial class CreateOrderPage : ContentPage
{
    private readonly FakeWarehouse _warehouse;
    private readonly ObservableCollection<OrderItem> _lines = new();

    public CreateOrderPage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        _warehouse = warehouse;

        ProductPicker.ItemsSource = _warehouse.Products;
        BindableLayout.SetItemsSource(LinesLayout, _lines);
    }

    private async void OnAddLine(object? sender, EventArgs e)
    {
        if (ProductPicker.SelectedItem is not Product product)
        {
            await DisplayAlert("Товар не выбран", "Выберите товар со склада.", "OK");
            return;
        }

        if (!int.TryParse(QtyEntry.Text, out var qty) || qty <= 0)
        {
            await DisplayAlert("Неверное количество", "Введите целое число больше нуля.", "OK");
            return;
        }

        var existing = _lines.FirstOrDefault(l => l.Product == product);
        var total = qty + (existing?.Quantity ?? 0);
        if (total > product.Free)
        {
            await DisplayAlert("Недостаточно товара", $"Свободно только {product.Free} шт.", "OK");
            return;
        }

        if (existing is null) _lines.Add(new OrderItem(product, qty));
        else existing.Quantity = total;

        QtyEntry.Text = "1";
        PriceCard.IsVisible = false; // расчёт устарел
    }

    private void OnRemoveLine(object? sender, EventArgs e)
    {
        if (sender is BindableObject { BindingContext: OrderItem line })
        {
            _lines.Remove(line);
            PriceCard.IsVisible = false;
        }
    }

    private void OnVipToggled(object? sender, ToggledEventArgs e) => PriceCard.IsVisible = false;

    private async void OnCalculate(object? sender, EventArgs e)
    {
        if (_lines.Count == 0)
        {
            await DisplayAlert("Нет товаров", "Добавьте хотя бы одну позицию.", "OK");
            return;
        }

        PriceLabel.Text = _warehouse.CalcPrice(_lines, VipSwitch.IsToggled).Text;
        PriceCard.IsVisible = true;
    }

    private async void OnCreate(object? sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim();
        var address = AddressEntry.Text?.Trim();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(address))
        {
            await DisplayAlert("Не все поля заполнены", "Укажите имя клиента и адрес доставки.", "OK");
            return;
        }

        if (_lines.Count == 0)
        {
            await DisplayAlert("Нет товаров", "Добавьте хотя бы одну позицию.", "OK");
            return;
        }

        _warehouse.CreateOrder(name, address, VipSwitch.IsToggled, _lines.ToList());
        await Shell.Current.GoToAsync("..");
    }
}
