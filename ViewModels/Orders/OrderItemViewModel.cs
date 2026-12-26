using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Orders;

/// <summary>
/// Позиция заказа в форме создания заказа.
/// </summary>
public class OrderItemViewModel
{
    /// <summary>
    /// Идентификатор выбранного товара.
    /// </summary>
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    /// <summary>
    /// Количество единиц выбранного товара.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше нуля")]
    [Display(Name = "Количество")]
    public int Quantity { get; set; } = 1;
}
