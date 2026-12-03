namespace Warehouse.Maui.Models;

public class Product : ObservableBase
{
    private int _free;
    private int _reserved;

    public string Name { get; init; } = "";
    public string Sku { get; init; } = "";
    public decimal Price { get; init; }
    public double WeightKg { get; init; }
    public double VolumeL { get; init; }
    public Zone Zone { get; init; }
    public bool IsFragile { get; init; }
    public bool IsHazardous { get; init; }
    public bool IsCold { get; init; }

    /// <summary>Свободно на складе.</summary>
    public int Free { get => _free; set => Set(ref _free, value); }

    /// <summary>В резерве под подтверждённые заказы.</summary>
    public int Reserved { get => _reserved; set => Set(ref _reserved, value); }

    public string Characteristics => $"{WeightKg:0.##} кг · {VolumeL:0.##} л · {Price:N0} ₽";
    public string PickerText => $"{Name} · {Price:N0} ₽";

    public List<TagItem> Tags
    {
        get
        {
            var list = new List<TagItem>();
            if (IsFragile) list.Add(Models.Tags.Fragile);
            if (IsHazardous) list.Add(Models.Tags.Hazardous);
            if (IsCold) list.Add(Models.Tags.Cold);
            return list;
        }
    }
}
