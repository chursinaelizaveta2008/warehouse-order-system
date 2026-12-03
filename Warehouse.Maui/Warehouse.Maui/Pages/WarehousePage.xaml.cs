using Warehouse.Maui.Models;
using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

public partial class WarehousePage : ContentPage
{
    private readonly FakeWarehouse _warehouse;
    private readonly List<ZoneChip> _chips;
    private Zone? _selectedZone;

    public WarehousePage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        _warehouse = warehouse;

        _chips = new List<ZoneChip>
        {
            new("Все", null) { IsSelected = true },
            new("Обычная", Zone.Normal),
            new("Хрупкая", Zone.Fragile),
            new("Охлаждённая", Zone.Cooled),
            new("Опасная", Zone.Hazardous),
        };
        BindableLayout.SetItemsSource(ChipsLayout, _chips);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyFilter(); // обновляем список после возврата с формы добавления
    }

    private void OnChipTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject { BindingContext: ZoneChip chip }) return;

        foreach (var c in _chips) c.IsSelected = c == chip;
        _selectedZone = chip.Zone;
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        ProductsList.ItemsSource = _warehouse.Products
            .Where(p => _selectedZone is null || p.Zone == _selectedZone)
            .ToList();
    }

    private async void OnAddProduct(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(AddProductPage));
}
