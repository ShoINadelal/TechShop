using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels;

public class OrderItemViewModel
{
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше нуля")]
    [Display(Name = "Количество")]
    public int Quantity { get; set; } = 1;
}

public class OrderFormViewModel
{
    [Required(ErrorMessage = "Выберите клиента")]
    [Display(Name = "Клиент")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Выберите адрес")]
    [Display(Name = "Адрес доставки")]
    public int AddressId { get; set; }

    public List<OrderItemViewModel> Items { get; set; } = new() { new OrderItemViewModel() };
}