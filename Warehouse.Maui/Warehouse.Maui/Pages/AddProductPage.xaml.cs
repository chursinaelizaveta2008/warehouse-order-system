using System.Globalization;
using Warehouse.Maui.Models;
using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

public partial class AddProductPage : ContentPage
{
    private readonly FakeWarehouse _warehouse;

    public AddProductPage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        _warehouse = warehouse;

        // Порядок совпадает с enum Zone.
        ZonePicker.ItemsSource = new List<string> { "Обычная", "Хрупкая", "Охлаждённая", "Опасная" };
        ZonePicker.SelectedIndex = 0;
    }

    // Выбор зоны сразу включает подходящий признак (можно поменять вручную).
    private void OnZoneChanged(object? sender, EventArgs e)
    {
        switch ((Zone)Math.Max(ZonePicker.SelectedIndex, 0))
        {
            case Zone.Fragile: FragileSwitch.IsToggled = true; break;
            case Zone.Cooled: ColdSwitch.IsToggled = true; break;
            case Zone.Hazardous: HazardSwitch.IsToggled = true; break;
        }
    }

    private async void OnSave(object? sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlert("Нет названия", "Укажите название товара.", "OK");
            return;
        }

        if (!TryDecimal(PriceEntry.Text, out var price) || price < 0 ||
            !TryDouble(WeightEntry.Text, out var weight) || weight < 0 ||
            !TryDouble(VolumeEntry.Text, out var volume) || volume < 0 ||
            !int.TryParse(QtyEntry.Text, out var qty) || qty < 0)
        {
            await DisplayAlert("Проверьте поля", "Цена, вес, объём и количество должны быть неотрицательными числами.", "OK");
            return;
        }

        var sku = SkuEntry.Text?.Trim();
        if (string.IsNullOrEmpty(sku))
            sku = $"WH-{_warehouse.Products.Count + 1001}";

        _warehouse.AddProduct(new Product
        {
            Name = name,
            Sku = sku,
            Price = price,
            WeightKg = weight,
            VolumeL = volume,
            Zone = (Zone)Math.Max(ZonePicker.SelectedIndex, 0),
            IsFragile = FragileSwitch.IsToggled,
            IsHazardous = HazardSwitch.IsToggled,
            IsCold = ColdSwitch.IsToggled,
            Free = qty,
            Reserved = 0
        });

        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancel(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    // Принимаем и «1,5», и «1.5».
    private static bool TryDouble(string? text, out double value) =>
        double.TryParse((text ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private static bool TryDecimal(string? text, out decimal value) =>
        decimal.TryParse((text ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
}
