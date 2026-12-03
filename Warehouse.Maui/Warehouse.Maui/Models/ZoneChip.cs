namespace Warehouse.Maui.Models;

/// <summary>Кнопка-фильтр зоны хранения в верхней панели вкладки «Склад».</summary>
public class ZoneChip : ObservableBase
{
    private bool _isSelected;

    public ZoneChip(string name, Zone? zone)
    {
        Name = name;
        Zone = zone;
    }

    public string Name { get; }

    /// <summary>null = «Все».</summary>
    public Zone? Zone { get; }

    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }
}
