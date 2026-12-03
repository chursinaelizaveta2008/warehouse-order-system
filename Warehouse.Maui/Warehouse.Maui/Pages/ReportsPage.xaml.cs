using Warehouse.Maui.Models;
using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

public partial class ReportsPage : ContentPage
{
    private readonly FakeWarehouse _warehouse;

    public ReportsPage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        _warehouse = warehouse;

        TypePicker.ItemsSource = new List<string>
        {
            "Упаковочный лист",
            "Манифест отгрузки",
            "Отчёт по остаткам на складе",
            "Отчёт по опасным и хрупким грузам"
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshOrders();
    }

    private void OnTypeChanged(object? sender, EventArgs e)
    {
        OrderBlock.IsVisible = TypePicker.SelectedIndex == 0;
        RefreshOrders();
    }

    // В упаковочный лист попадают только заказы, у которых уже есть коробки.
    private void RefreshOrders()
    {
        if (TypePicker.SelectedIndex != 0) return;
        OrderPicker.ItemsSource = _warehouse.Orders.Where(o => o.Boxes.Count > 0).ToList();
    }

    private async void OnGenerate(object? sender, EventArgs e)
    {
        List<ReportRow> rows;

        switch (TypePicker.SelectedIndex)
        {
            case 0:
                if (OrderPicker.SelectedItem is not Order order)
                {
                    await DisplayAlert("Выберите заказ", "Для упаковочного листа нужно выбрать заказ.", "OK");
                    return;
                }
                rows = _warehouse.BuildPackingList(order);
                break;
            case 1:
                rows = _warehouse.BuildManifest();
                break;
            case 2:
                rows = _warehouse.BuildStockReport();
                break;
            case 3:
                rows = _warehouse.BuildHazardReport();
                break;
            default:
                await DisplayAlert("Выберите отчёт", "Сначала выберите тип отчёта.", "OK");
                return;
        }

        ReportTitle.Text = $"{TypePicker.SelectedItem} · {DateTime.Now:dd.MM.yyyy HH:mm}";
        BindableLayout.SetItemsSource(RowsLayout, rows);
        HintLabel.IsVisible = false;
        ResultCard.IsVisible = true;
    }
}
