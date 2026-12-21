using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels;

public class ReviewFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Выберите товар")]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Выберите пользователя")]
    [Display(Name = "Пользователь")]
    public int UserId { get; set; }

    [Range(1, 5, ErrorMessage = "Оценка от 1 до 5")]
    [Display(Name = "Оценка")]
    public int Rating { get; set; } = 5;

    [Display(Name = "Комментарий")]
    public string? Comment { get; set; }
}