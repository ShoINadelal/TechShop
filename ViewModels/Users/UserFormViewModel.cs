using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Users;

/// <summary>
/// Модель формы создания и редактирования пользователя.
/// </summary>
public class UserFormViewModel
{
    /// <summary>
    /// Идентификатор редактируемого пользователя; null при создании нового пользователя.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Идентификатор роли пользователя.
    /// </summary>
    [Required(ErrorMessage = "Выберите роль")]
    [Display(Name = "Роль")]
    public int RoleId { get; set; }

    /// <summary>
    /// Email пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите email")]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// ФИО пользователя.
    /// </summary>
    [Required(ErrorMessage = "Введите ФИО")]
    [StringLength(150)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Контактный телефон пользователя.
    /// </summary>
    [Phone(ErrorMessage = "Некорректный номер телефона")]
    [StringLength(20)]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    /// <summary>
    /// Пароль пользователя; при редактировании можно оставить пустым, чтобы не менять пароль.
    /// </summary>
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать от 6 до 100 символов")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string? Password { get; set; }

    /// <summary>
    /// Подтверждение пароля пользователя.
    /// </summary>
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    [Display(Name = "Повторите пароль")]
    public string? PasswordConfirm { get; set; }
}
