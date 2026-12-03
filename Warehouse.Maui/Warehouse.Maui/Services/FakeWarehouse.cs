using System.Collections.ObjectModel;
using Warehouse.Maui.Models;

namespace Warehouse.Maui.Services;

/// <summary>
/// ВРЕМЕННЫЕ тестовые данные и «логика» для вёрстки экранов.
/// Позже этот класс заменяется настоящими сервисами из Warehouse.Application
/// (IOrderService, IStockService, IReportService ...), а экраны остаются теми же.
/// </summary>
public class FakeWarehouse
{
    private const int LowStockThreshold = 3;
    private int _nextOrderId = 104;

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Order> Orders { get; } = new();   // новые заказы сверху
    public ObservableCollection<EventRecord> Events { get; } = new(); // новые события сверху

    public FakeWarehouse() => Seed();

    // ───────────────────────── тестовые данные ─────────────────────────

    private void Seed()
    {
        var laptop = new Product { Name = "Ноутбук ASUS VivoBook", Sku = "WH-1001", Price = 64990, WeightKg = 2.1, VolumeL = 8,  Zone = Zone.Normal,    IsFragile = true,  Free = 4,  Reserved = 1 };
        var mouse  = new Product { Name = "Мышь беспроводная",     Sku = "WH-1002", Price = 1290,  WeightKg = 0.1, VolumeL = 0.3, Zone = Zone.Normal,                       Free = 40, Reserved = 0 };
        var pan    = new Product { Name = "Сковорода чугунная",    Sku = "WH-1010", Price = 2490,  WeightKg = 4.5, VolumeL = 3,  Zone = Zone.Normal,                       Free = 7,  Reserved = 0 };
        var powder = new Product { Name = "Стиральный порошок 3 кг", Sku = "WH-2001", Price = 790, WeightKg = 3.2, VolumeL = 4,  Zone = Zone.Hazardous, IsHazardous = true, Free = 25, Reserved = 2 };
        var gel    = new Product { Name = "Гель для чистки труб",  Sku = "WH-2002", Price = 450,   WeightKg = 1.2, VolumeL = 1.5, Zone = Zone.Hazardous, IsHazardous = true, Free = 14, Reserved = 0 };
        var vase   = new Product { Name = "Стеклянная ваза",       Sku = "WH-3001", Price = 1890,  WeightKg = 1.4, VolumeL = 6,  Zone = Zone.Fragile,   IsFragile = true,  Free = 12, Reserved = 1 };
        var set    = new Product { Name = "Фарфоровый сервиз",     Sku = "WH-3002", Price = 6700,  WeightKg = 5.5, VolumeL = 20, Zone = Zone.Fragile,   IsFragile = true,  Free = 4,  Reserved = 0 };
        var milk   = new Product { Name = "Молоко 1 л",            Sku = "WH-4001", Price = 95,    WeightKg = 1.0, VolumeL = 1,  Zone = Zone.Cooled,    IsCold = true,     Free = 60, Reserved = 0 };

        foreach (var p in new[] { laptop, mouse, pan, powder, gel, vase, set, milk })
            Products.Add(p);

        // Новые сверху: №103 → №102 → №101
        Orders.Add(MakeOrder(103, "Олег Кузнецов",  "г. Екатеринбург, ул. Ленина, 24, кв. 15", true,  OrderStatus.Created,   (laptop, 2), (mouse, 2), (milk, 6)));
        Orders.Add(MakeOrder(102, "Анна Смирнова",  "г. Екатеринбург, ул. Мира, 32",           false, OrderStatus.Packed,    (laptop, 1), (vase, 1), (powder, 2)));
        Orders.Add(MakeOrder(101, "Иван Петров",    "г. Екатеринбург, пр. Космонавтов, 8",     true,  OrderStatus.Delivered, (pan, 1), (gel, 2)));

        Events.Add(new EventRecord { Time = DateTime.Now.AddHours(-1),  Text = "Заказ №102 упакован" });
        Events.Add(new EventRecord { Time = DateTime.Now.AddHours(-3),  Text = "Внимание: товар «Фарфоровый сервиз» заканчивается", IsWarning = true });
        Events.Add(new EventRecord { Time = DateTime.Now.AddHours(-5),  Text = "Заказ №101 доставлен" });
    }

    private Order MakeOrder(int id, string name, string address, bool vip, OrderStatus status,
                            params (Product product, int qty)[] lines)
    {
        var items = lines.Select(l => new OrderItem(l.product, l.qty)).ToList();
        var order = new Order
        {
            Id = id,
            CustomerName = name,
            Address = address,
            IsVip = vip,
            Items = items,
            Total = CalcPrice(items, vip).Total,
            CreatedAt = DateTime.Now.AddHours(-id % 24)
        };

        if (status is OrderStatus.Packed or OrderStatus.Delivered)
            foreach (var box in BuildBoxes(items))
                order.Boxes.Add(box);

        order.Status = status;
        return order;
    }

    // ───────────────────────── склад ─────────────────────────

    public void AddProduct(Product product) => Products.Add(product);

    // ───────────────────────── заказы ─────────────────────────

    public PriceBreakdown CalcPrice(IEnumerable<OrderItem> items, bool isVip)
    {
        var list = items.ToList();
        var subtotal = list.Sum(i => i.Sum);

        decimal percent = 0;
        var parts = new List<string>();
        if (isVip) { percent += 10; parts.Add("VIP 10%"); }
        if (subtotal >= 20000) { percent += 5; parts.Add("за объём 5%"); }

        var note = parts.Count == 0 ? "Скидка" : "Скидка (" + string.Join(" + ", parts) + ")";
        var discount = Math.Round(subtotal * percent / 100m);

        var weight = list.Sum(i => i.Product.WeightKg * i.Quantity);
        var delivery = Math.Round(200m + 30m * (decimal)weight);

        return new PriceBreakdown(subtotal, discount, delivery, note);
    }

    public Order CreateOrder(string customer, string address, bool isVip, List<OrderItem> items)
    {
        var order = new Order
        {
            Id = _nextOrderId++,
            CustomerName = customer,
            Address = address,
            IsVip = isVip,
            Items = items,
            Total = CalcPrice(items, isVip).Total
        };
        Orders.Insert(0, order);
        AddEvent($"Заказ №{order.Id} создан");
        return order;
    }

    /// <returns>Текст ошибки или null, если всё получилось.</returns>
    public string? Confirm(Order order)
    {
        var shortages = order.Items.Where(i => i.Product.Free < i.Quantity).ToList();
        if (shortages.Count > 0)
        {
            AddEvent($"Заказ №{order.Id} не подтверждён: не хватает товара", warning: true);
            return "Не хватает товара: " + string.Join("; ",
                shortages.Select(i => $"{i.Product.Name} (нужно {i.Quantity}, свободно {i.Product.Free})"));
        }

        foreach (var item in order.Items)
        {
            item.Product.Free -= item.Quantity;
            item.Product.Reserved += item.Quantity;
        }

        order.Status = OrderStatus.Confirmed;
        AddEvent($"Заказ №{order.Id} подтверждён");

        foreach (var product in order.Items.Select(i => i.Product).Distinct())
            CheckLowStock(product);

        return null;
    }

    public void Pack(Order order)
    {
        order.Boxes.Clear();
        foreach (var box in BuildBoxes(order.Items))
            order.Boxes.Add(box);

        order.Status = OrderStatus.Packed;
        AddEvent($"Заказ №{order.Id} упакован");
    }

    public void Deliver(Order order)
    {
        foreach (var item in order.Items)
            item.Product.Reserved -= item.Quantity;

        order.Status = OrderStatus.Delivered;
        AddEvent($"Заказ №{order.Id} доставлен");
    }

    public void Cancel(Order order)
    {
        if (order.Status == OrderStatus.Confirmed)
        {
            foreach (var item in order.Items)
            {
                item.Product.Reserved -= item.Quantity;
                item.Product.Free += item.Quantity;
            }
        }

        order.Status = OrderStatus.Cancelled;
        AddEvent($"Заказ №{order.Id} отменён");
    }

    // ───────────────────────── упаковка (упрощённая заглушка) ─────────────────────────

    private static List<Box> BuildBoxes(IEnumerable<OrderItem> items)
    {
        var list = items.ToList();

        var groups = new (TagItem Mark, ContainerType Type, List<OrderItem> Items)[]
        {
            (Tags.Hazardous, ContainerType.Standard,   list.Where(i => i.Product.IsHazardous).ToList()),
            (Tags.Fragile,   ContainerType.Reinforced, list.Where(i => !i.Product.IsHazardous && i.Product.IsFragile).ToList()),
            (Tags.Cold,      ContainerType.Standard,   list.Where(i => !i.Product.IsHazardous && !i.Product.IsFragile && i.Product.IsCold).ToList()),
            (Tags.Normal,    ContainerType.Standard,   list.Where(i => !i.Product.IsHazardous && !i.Product.IsFragile && !i.Product.IsCold).ToList()),
        };

        var boxes = new List<Box>();
        foreach (var g in groups)
        {
            if (g.Items.Count == 0) continue;
            boxes.Add(new Box
            {
                Number = boxes.Count + 1,
                Type = g.Type,
                Mark = g.Mark,
                Contents = g.Items.Select(i => i.Title).ToList(),
                WeightKg = g.Items.Sum(i => i.Product.WeightKg * i.Quantity),
                VolumeL = g.Items.Sum(i => i.Product.VolumeL * i.Quantity)
            });
        }
        return boxes;
    }

    // ───────────────────────── журнал событий ─────────────────────────

    private void AddEvent(string text, bool warning = false) =>
        Events.Insert(0, new EventRecord { Text = text, IsWarning = warning });

    private void CheckLowStock(Product product)
    {
        if (product.Free == 0)
            AddEvent($"Внимание: товар «{product.Name}» закончился", warning: true);
        else if (product.Free <= LowStockThreshold)
            AddEvent($"Внимание: товар «{product.Name}» заканчивается (осталось {product.Free})", warning: true);
    }

    // ───────────────────────── отчёты ─────────────────────────

    public List<ReportRow> BuildPackingList(Order order)
    {
        var rows = new List<ReportRow>
        {
            new($"Заказ №{order.Id} · {order.CustomerName}", Tags.ForStatus(order.Status).Text, true),
            new(order.Address)
        };

        if (order.Boxes.Count == 0)
        {
            rows.Add(new("У заказа пока нет упакованных коробок"));
            return rows;
        }

        foreach (var box in order.Boxes)
        {
            rows.Add(new($"{box.Title} · {box.TypeTag.Text} · {box.Mark.Text}", $"{box.WeightKg:0.##} кг", true));
            foreach (var line in box.Contents)
                rows.Add(new("• " + line));
        }
        return rows;
    }

    public List<ReportRow> BuildManifest()
    {
        var delivered = Orders.Where(o => o.Status == OrderStatus.Delivered).ToList();
        var rows = new List<ReportRow>();

        if (delivered.Count == 0)
        {
            rows.Add(new("Доставленных заказов пока нет"));
            return rows;
        }

        foreach (var order in delivered)
        {
            rows.Add(new($"№{order.Id} · {order.CustomerName}", $"{order.TotalWeightKg:0.##} кг", true));
            rows.Add(new(order.Address));
        }

        rows.Add(new($"Всего заказов: {delivered.Count}", $"{delivered.Sum(o => o.TotalWeightKg):0.##} кг", true));
        return rows;
    }

    public List<ReportRow> BuildStockReport()
    {
        var rows = new List<ReportRow> { new("Товар", "Свободно / в резерве", true) };
        foreach (var p in Products)
            rows.Add(new($"{p.Name} ({p.Sku})", $"{p.Free} / {p.Reserved}"));
        return rows;
    }

    public List<ReportRow> BuildHazardReport()
    {
        var rows = new List<ReportRow> { new("Опасные грузы", "Всего, шт.", true) };

        var hazardous = Products.Where(p => p.IsHazardous).ToList();
        rows.AddRange(hazardous.Count == 0
            ? new[] { new ReportRow("Нет") }
            : hazardous.Select(p => new ReportRow(p.Name, $"{p.Free + p.Reserved}")));

        rows.Add(new("Хрупкие грузы", "Всего, шт.", true));

        var fragile = Products.Where(p => p.IsFragile).ToList();
        rows.AddRange(fragile.Count == 0
            ? new[] { new ReportRow("Нет") }
            : fragile.Select(p => new ReportRow(p.Name, $"{p.Free + p.Reserved}")));

        return rows;
    }
}
