using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Orders;

/// <summary>
/// Модель формы создания заказа.
/// </summary>
public class OrderFormViewModel
{
    /// <summary>
    /// Идентификатор клиента, оформляющего заказ.
    /// </summary>
    [Required(ErrorMessage = "Выберите клиента")]
    [Display(Name = "Клиент")]
    public int UserId { get; set; }

    /// <summary>
    /// Идентификатор адреса доставки.
    /// </summary>
    [Required(ErrorMessage = "Выберите адрес")]
    [Display(Name = "Адрес доставки")]
    public int AddressId { get; set; }

    /// <summary>
    /// Позиции заказа: выбранные товары и их количество.
    /// </summary>
    public List<OrderItemViewModel> Items { get; set; } = new() { new OrderItemViewModel() };
}
