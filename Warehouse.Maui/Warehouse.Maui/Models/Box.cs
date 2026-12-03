namespace Warehouse.Maui.Models;

/// <summary>Тара (коробка), в которую упакована часть заказа.</summary>
public class Box
{
    public int Number { get; init; }
    public ContainerType Type { get; init; }
    public TagItem Mark { get; init; } = Tags.Normal;
    public List<string> Contents { get; init; } = new();
    public double WeightKg { get; init; }
    public double VolumeL { get; init; }

    public string Title => $"Тара {Number}";
    public TagItem TypeTag => Type == ContainerType.Reinforced ? Tags.Reinforced : Tags.Standard;
    public string SizeText => $"Вес: {WeightKg:0.##} кг · Объём: {VolumeL:0.##} л";
}
