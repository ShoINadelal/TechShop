using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Account;

/// <summary>
/// Модель формы самостоятельной регистрации клиента.
/// </summary>
public class RegisterViewModel
{
    /// <summary>
    /// Email нового пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите email")]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// ФИО нового пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите ФИО")]
    [StringLength(150)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Контактный телефон пользователя; необязательное поле.
    /// </summary>
    [Phone(ErrorMessage = "Некорректный номер телефона")]
    [StringLength(20)]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    /// <summary>
    /// Пароль нового пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите пароль")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать от 6 до 100 символов")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Подтверждение пароля.
    /// </summary>
    [Required(ErrorMessage = "Повторите пароль")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    [Display(Name = "Повторите пароль")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
