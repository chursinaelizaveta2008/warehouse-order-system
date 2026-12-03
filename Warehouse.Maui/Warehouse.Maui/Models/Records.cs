namespace Warehouse.Maui.Models;

/// <summary>Строка отчёта: слева текст, справа значение. Заголовки выводятся жирным.</summary>
public record ReportRow(string Left, string Right = "", bool IsHeader = false);

/// <summary>Расчёт стоимости заказа.</summary>
public record PriceBreakdown(decimal Subtotal, decimal Discount, decimal Delivery, string DiscountNote)
{
    public decimal Total => Subtotal - Discount + Delivery;

    public string Text =>
        $"Товары: {Subtotal:N0} ₽\n{DiscountNote}: −{Discount:N0} ₽\nДоставка: {Delivery:N0} ₽\nИтого: {Total:N0} ₽";
}
