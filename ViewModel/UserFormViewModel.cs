using System.ComponentModel.DataAnnotations;

namespace TechShop.ViewModels;

public class UserFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Выберите роль")]
    [Display(Name = "Роль")]
    public int RoleId { get; set; }

    [Required(ErrorMessage = "Введите email")]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите ФИО")]
    [StringLength(150)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    [Required]
    [Display(Name = "Хеш пароля")]
    public string PasswordHash { get; set; } = "hash";
}