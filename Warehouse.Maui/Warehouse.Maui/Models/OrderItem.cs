namespace Warehouse.Maui.Models;

public class OrderItem : ObservableBase
{
    private int _quantity;

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        _quantity = quantity;
    }

    public Product Product { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (!Set(ref _quantity, value)) return;
            Raise(nameof(Title));
            Raise(nameof(SumText));
        }
    }

    public decimal Sum => Product.Price * Quantity;
    public string Title => $"{Product.Name} × {Quantity}";
    public string SumText => $"{Sum:N0} ₽";
}
