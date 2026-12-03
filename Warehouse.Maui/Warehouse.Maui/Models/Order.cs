using System.Collections.ObjectModel;

namespace Warehouse.Maui.Models;

public class Order : ObservableBase
{
    private OrderStatus _status = OrderStatus.Created;

    public int Id { get; init; }
    public string CustomerName { get; init; } = "";
    public string Address { get; init; } = "";
    public bool IsVip { get; init; }
    public decimal Total { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public List<OrderItem> Items { get; init; } = new();
    public ObservableCollection<Box> Boxes { get; } = new();

    public OrderStatus Status
    {
        get => _status;
        set
        {
            if (!Set(ref _status, value)) return;
            Raise(nameof(StatusTag));
            Raise(nameof(CanConfirm));
            Raise(nameof(CanPack));
            Raise(nameof(CanDeliver));
            Raise(nameof(CanCancel));
            Raise(nameof(IsFinal));
        }
    }

    // Какие кнопки смены статуса доступны сейчас.
    public bool CanConfirm => Status == OrderStatus.Created;
    public bool CanPack => Status == OrderStatus.Confirmed;
    public bool CanDeliver => Status == OrderStatus.Packed;
    public bool CanCancel => Status is OrderStatus.Created or OrderStatus.Confirmed;
    public bool IsFinal => Status is OrderStatus.Delivered or OrderStatus.Cancelled;

    public TagItem StatusTag => Tags.ForStatus(Status);
    public string Title => $"Заказ №{Id}";
    public string PickerText => $"№{Id} · {CustomerName}";
    public string ClientTypeText => IsVip ? "VIP" : "Обычный";
    public string TotalText => $"{Total:N0} ₽";
    public string ItemsSummary => string.Join(", ", Items.Select(i => i.Title));
    public double TotalWeightKg => Items.Sum(i => i.Product.WeightKg * i.Quantity);
}
