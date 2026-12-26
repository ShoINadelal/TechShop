namespace TechShop.ViewModels.Orders;

/// <summary>
/// Строка таблицы заказов с данными клиента, доставки, оплаты и состава заказа.
/// </summary>
public class OrderSummaryRow
{
    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Дата и время создания заказа.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// ФИО клиента, оформившего заказ.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Email клиента, оформившего заказ.
    /// </summary>
    public string CustomerEmail { get; set; } = string.Empty;

    /// <summary>
    /// Город доставки.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Улица доставки.
    /// </summary>
    public string Street { get; set; } = string.Empty;

    /// <summary>
    /// Номер дома доставки.
    /// </summary>
    public string Building { get; set; } = string.Empty;

    /// <summary>
    /// Номер квартиры; null, если квартира не указана.
    /// </summary>
    public string? Apartment { get; set; }

    /// <summary>
    /// Код статуса заказа.
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Сумма заказа в рублях.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Количество различных товарных позиций в заказе.
    /// </summary>
    public int PositionsCount { get; set; }

    /// <summary>
    /// Суммарное количество единиц товара в заказе.
    /// </summary>
    public int ItemsCount { get; set; }

    /// <summary>
    /// Количество платежей по заказу.
    /// </summary>
    public int PaymentsCount { get; set; }

    /// <summary>
    /// Статус последнего платежа по заказу; null, если платежей нет.
    /// </summary>
    public string? LastPaymentStatus { get; set; }

    /// <summary>
    /// Адрес доставки одной строкой для отображения в таблице.
    /// </summary>
    public string AddressText =>
        $"{City}, {Street}, д. {Building}" +
        (string.IsNullOrWhiteSpace(Apartment) ? "" : $", кв. {Apartment}");

    /// <summary>
    /// Признак наличия у заказа информации о платеже.
    /// </summary>
    public bool HasPayment => PaymentsCount > 0 && !string.IsNullOrWhiteSpace(LastPaymentStatus);
}
