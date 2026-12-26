using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Categories;

/// <summary>
/// Модель формы создания и редактирования категории.
/// </summary>
public class CategoryFormViewModel
{
    /// <summary>
    /// Идентификатор редактируемой категории; null при создании новой категории.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Название категории.
    /// </summary>
    [Required(ErrorMessage = "Введите название категории")]
    [StringLength(100)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор родительской категории; null для корневого раздела.
    /// </summary>
    [Display(Name = "Родительская категория")]
    public int? ParentId { get; set; }
}
