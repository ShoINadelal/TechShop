using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Account;

/// <summary>
/// Модель формы входа в учётную запись.
/// </summary>
public class LoginViewModel
{
    /// <summary>
    /// Email пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите email")]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Пароль пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите пароль")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Признак того, что сессию нужно сохранить между запусками браузера.
    /// </summary>
    [Display(Name = "Запомнить меня")]
    public bool RememberMe { get; set; }
}
