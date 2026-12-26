using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Reviews;

/// <summary>
/// Модель формы создания и редактирования отзыва.
/// </summary>
public class ReviewFormViewModel
{
    /// <summary>
    /// Идентификатор редактируемого отзыва; null при создании нового отзыва.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Идентификатор товара, к которому относится отзыв.
    /// </summary>
    [Required(ErrorMessage = "Выберите товар")]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    /// <summary>
    /// Идентификатор пользователя, оставившего отзыв.
    /// </summary>
    [Required(ErrorMessage = "Выберите пользователя")]
    [Display(Name = "Пользователь")]
    public int UserId { get; set; }

    /// <summary>
    /// Оценка товара по пятибалльной шкале.
    /// </summary>
    [Range(1, 5, ErrorMessage = "Оценка от 1 до 5")]
    [Display(Name = "Оценка")]
    public int Rating { get; set; } = 5;

    /// <summary>
    /// Текст комментария к отзыву.
    /// </summary>
    [Display(Name = "Комментарий")]
    public string? Comment { get; set; }
}
