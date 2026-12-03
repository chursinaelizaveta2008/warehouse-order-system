using Warehouse.Maui.Services;

namespace Warehouse.Maui.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(FakeWarehouse warehouse)
    {
        InitializeComponent();
        // ObservableCollection: новые события (сверху) появляются сами.
        EventsList.ItemsSource = warehouse.Events;
    }
}
