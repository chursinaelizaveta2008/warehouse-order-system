using Microsoft.Maui.Graphics;

namespace Warehouse.Maui.Models;

// Порядок Zone совпадает с порядком в выпадающем списке формы добавления товара.
public enum Zone { Normal, Fragile, Cooled, Hazardous }

public enum OrderStatus { Created, Confirmed, Packed, Delivered, Cancelled }

public enum ContainerType { Standard, Reinforced }

/// <summary>Цветной бейдж: текст + цвет фона + цвет текста.</summary>
public record TagItem(string Text, Color Background, Color Foreground);

/// <summary>Готовые бейджи. Чтобы поменять цвета, достаточно поправить их здесь.</summary>
public static class Tags
{
    public static readonly TagItem Fragile    = new("Хрупкое",     Color.FromArgb("#FEF3C7"), Color.FromArgb("#92400E"));
    public static readonly TagItem Hazardous  = new("Опасное",     Color.FromArgb("#FEE2E2"), Color.FromArgb("#991B1B"));
    public static readonly TagItem Cold       = new("Холодное",    Color.FromArgb("#DBEAFE"), Color.FromArgb("#1E40AF"));
    public static readonly TagItem Normal     = new("Обычное",     Color.FromArgb("#E5E7EB"), Color.FromArgb("#374151"));
    public static readonly TagItem Reinforced = new("Усиленная",   Color.FromArgb("#EDE9FE"), Color.FromArgb("#5B21B6"));
    public static readonly TagItem Standard   = new("Стандартная", Color.FromArgb("#E5E7EB"), Color.FromArgb("#374151"));

    public static TagItem ForStatus(OrderStatus status) => status switch
    {
        OrderStatus.Created   => new("Создан",     Color.FromArgb("#E5E7EB"), Color.FromArgb("#374151")),
        OrderStatus.Confirmed => new("Подтверждён", Color.FromArgb("#E0E7FF"), Color.FromArgb("#3730A3")),
        OrderStatus.Packed    => new("Упакован",   Color.FromArgb("#EDE9FE"), Color.FromArgb("#5B21B6")),
        OrderStatus.Delivered => new("Доставлен",  Color.FromArgb("#DCFCE7"), Color.FromArgb("#166534")),
        OrderStatus.Cancelled => new("Отменён",    Color.FromArgb("#FEE2E2"), Color.FromArgb("#991B1B")),
        _ => Normal
    };
}
