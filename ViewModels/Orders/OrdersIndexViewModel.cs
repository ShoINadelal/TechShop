namespace TechShop.ViewModels.Orders;

/// <summary>
/// Модель страницы списка заказов: сводные показатели, фильтры и строки таблицы.
/// </summary>
public class OrdersIndexViewModel
{
    /// <summary>
    /// Заказы, отображаемые в таблице с учётом фильтров.
    /// </summary>
    public List<OrderSummaryRow> Orders { get; set; } = new();

    /// <summary>
    /// Поисковый запрос по номеру заказа, клиенту или email.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Код выбранного фильтра по статусу заказа.
    /// </summary>
    public string? StatusFilter { get; set; }

    /// <summary>
    /// Общее количество заказов в системе.
    /// </summary>
    public int TotalOrders { get; set; }

    /// <summary>
    /// Общая сумма всех заказов.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Количество активных заказов (новые, в обработке, оплаченные и отправленные).
    /// </summary>
    public int ActiveOrders { get; set; }

    /// <summary>
    /// Список статусов заказов с количеством заказов в каждом для фильтра.
    /// </summary>
    public List<OrderStatusOption> Statuses { get; set; } = new();

    /// <summary>
    /// Средняя сумма заказа.
    /// </summary>
    public decimal AverageCheck => TotalOrders == 0 ? 0m : TotalAmount / TotalOrders;

    /// <summary>
    /// Сумма отфильтрованных заказов.
    /// </summary>
    public decimal FilteredAmount => Orders.Sum(o => o.TotalAmount);

    /// <summary>
    /// Признак того, что задан хотя бы один фильтр.
    /// </summary>
    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(StatusFilter);

    /// <summary>
    /// Возвращает русскоязычное название статуса заказа.
    /// </summary>
    /// <param name="status">Код статуса заказа.</param>
    /// <returns>Название статуса для отображения пользователю.</returns>
    public static string StatusLabel(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return "—";

        return status.Trim().ToUpperInvariant() switch
        {
            "NEW" => "Новый",
            "PROCESSING" => "В обработке",
            "PAID" => "Оплачен",
            "SHIPPED" => "Отправлен",
            "DELIVERED" => "Доставлен",
            "CANCELLED" => "Отменён",
            _ => status
        };
    }

    /// <summary>
    /// Возвращает CSS-классы Bootstrap для бейджа статуса заказа.
    /// </summary>
    /// <param name="status">Код статуса заказа.</param>
    /// <returns>Строка с CSS-классами бейджа.</returns>
    public static string StatusBadgeClass(string? status) => status?.Trim().ToUpperInvariant() switch
    {
        "NEW" => "bg-primary",
        "PROCESSING" => "bg-warning text-dark",
        "PAID" => "bg-success",
        "SHIPPED" => "bg-info text-dark",
        "DELIVERED" => "bg-success",
        "CANCELLED" => "bg-danger",
        _ => "bg-secondary"
    };

    /// <summary>
    /// Возвращает русскоязычное название статуса платежа.
    /// </summary>
    /// <param name="status">Код статуса платежа.</param>
    /// <returns>Название статуса платежа для отображения пользователю.</returns>
    public static string PaymentLabel(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return "—";

        return status.Trim().ToUpperInvariant() switch
        {
            "SUCCESS" or "PAID" or "COMPLETED" => "Оплачен",
            "PENDING" => "Ожидает оплаты",
            "FAILED" or "REJECTED" or "DECLINED" => "Отклонён",
            "REFUNDED" => "Возврат",
            _ => status
        };
    }

    /// <summary>
    /// Возвращает CSS-классы Bootstrap для бейджа статуса платежа.
    /// </summary>
    /// <param name="status">Код статуса платежа.</param>
    /// <returns>Строка с CSS-классами бейджа.</returns>
    public static string PaymentBadgeClass(string? status) => status?.Trim().ToUpperInvariant() switch
    {
        "SUCCESS" or "PAID" or "COMPLETED" => "bg-success",
        "PENDING" => "bg-warning text-dark",
        "FAILED" or "REJECTED" or "DECLINED" => "bg-danger",
        "REFUNDED" => "bg-info text-dark",
        _ => "bg-secondary"
    };
}
