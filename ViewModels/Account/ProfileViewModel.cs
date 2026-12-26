using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels.Account;

/// <summary>
/// Модель страницы личного кабинета с редактируемыми контактными данными.
/// </summary>
public class ProfileViewModel
{
    /// <summary>
    /// Email пользователя; отображается только для чтения.
    /// </summary>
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
    /// Дата и время регистрации пользователя.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
