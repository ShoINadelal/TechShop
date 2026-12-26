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
    [Phone]
    [StringLength(20)]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    /// <summary>
    /// Хеш пароля пользователя.
    /// </summary>
    [Required]
    [Display(Name = "Хеш пароля")]
    public string PasswordHash { get; set; } = "hash";
}
