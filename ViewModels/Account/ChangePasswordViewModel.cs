using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Account;

/// <summary>
/// Модель формы смены пароля текущего пользователя.
/// </summary>
public class ChangePasswordViewModel
{
    /// <summary>
    /// Текущий пароль для подтверждения операции.
    /// </summary>
    [Required(ErrorMessage = "Введите текущий пароль")]
    [DataType(DataType.Password)]
    [Display(Name = "Текущий пароль")]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>
    /// Новый пароль.
    /// </summary>
    [Required(ErrorMessage = "Введите новый пароль")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать от 6 до 100 символов")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль")]
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>
    /// Подтверждение нового пароля.
    /// </summary>
    [Required(ErrorMessage = "Повторите новый пароль")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Пароли не совпадают")]
    [Display(Name = "Повторите новый пароль")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
