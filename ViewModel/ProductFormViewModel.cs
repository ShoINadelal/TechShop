using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels;

public class ProductFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Выберите категорию")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Выберите бренд")]
    [Display(Name = "Бренд")]
    public int BrandId { get; set; }

    [Display(Name = "Поставщик")]
    public int? SupplierId { get; set; }

    [Required(ErrorMessage = "Введите артикул")]
    [StringLength(50)]
    [Display(Name = "Артикул (SKU)")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите название")]
    [StringLength(200)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Range(0, 10000000, ErrorMessage = "Цена должна быть неотрицательной")]
    [Display(Name = "Цена, ₽")]
    public decimal Price { get; set; }
}