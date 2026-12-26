namespace TechShop.ViewModels.Orders;

/// <summary>
/// Вариант фильтра по статусу заказа с количеством заказов в этом статусе.
/// </summary>
public class OrderStatusOption
{
    /// <summary>
    /// Код статуса заказа.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Отображаемое название статуса.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Количество заказов в данном статусе.
    /// </summary>
    public int Count { get; set; }
}
