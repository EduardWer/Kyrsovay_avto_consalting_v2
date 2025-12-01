using System.ComponentModel.DataAnnotations;

namespace Auto_shop_site.Models;

public class EditUserViewModel
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Телефон обязателен")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "ФИО обязательно")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Тип пользователя обязателен")]
    public string UserType { get; set; }

    [Required(ErrorMessage = "Город обязателен")]
    public string City { get; set; }
}