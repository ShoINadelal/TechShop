using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels;

public class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Введите название категории")]
    [StringLength(100)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Родительская категория")]
    public int? ParentId { get; set; }
}