using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Products;

/// <summary>
/// Модель формы создания и редактирования товара.
/// </summary>
public class ProductFormViewModel
{
    /// <summary>
    /// Идентификатор редактируемого товара; null при создании нового товара.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Идентификатор категории товара.
    /// </summary>
    [Required(ErrorMessage = "Выберите категорию")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Идентификатор бренда товара.
    /// </summary>
    [Required(ErrorMessage = "Выберите бренд")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите бренд")]
    [Display(Name = "Бренд")]
    public int BrandId { get; set; }

    /// <summary>
    /// Идентификатор поставщика товара; null, если поставщик не выбран.
    /// </summary>
    [Display(Name = "Поставщик")]
    public int? SupplierId { get; set; }

    /// <summary>
    /// Артикул товара (SKU).
    /// </summary>
    [Required(ErrorMessage = "Введите артикул")]
    [StringLength(50)]
    [Display(Name = "Артикул (SKU)")]
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Название товара.
    /// </summary>
    [Required(ErrorMessage = "Введите название")]
    [StringLength(200)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание товара.
    /// </summary>
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    /// <summary>
    /// Цена товара в рублях.
    /// </summary>
    [Range(0, 10000000, ErrorMessage = "Цена должна быть неотрицательной")]
    [Display(Name = "Цена, ₽")]
    public decimal Price { get; set; }

    /// <summary>
    /// Файлы изображений, загружаемые с формой товара.
    /// </summary>
    [Display(Name = "Добавить изображения")]
    public List<IFormFile>? ImageFiles { get; set; }

    /// <summary>
    /// Уже сохранённые изображения товара для управления ими в форме редактирования.
    /// </summary>
    public List<ProductImageInfoViewModel> ExistingImages { get; set; } = new();
}
