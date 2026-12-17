using System.ComponentModel.DataAnnotations;

namespace NPO_Workflow.ViewModels.Admin;

public class ChangeUserPasswordViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите новый пароль.")]
    [StringLength(128, MinimumLength = 10,
        ErrorMessage = "Пароль должен содержать от 10 до 128 символов.")]
    [RegularExpression(
        @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d)(?=.*[^\p{L}\d\s]).+$",
        ErrorMessage = "Пароль должен содержать заглавную и строчную буквы, цифру и специальный символ.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Повторите новый пароль.")]
    [Compare(nameof(Password),
        ErrorMessage = "Пароли не совпадают.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}