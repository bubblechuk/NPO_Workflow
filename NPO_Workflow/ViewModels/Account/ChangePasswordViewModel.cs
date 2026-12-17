using System.ComponentModel.DataAnnotations;

namespace NPO_Workflow.ViewModels.Account;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Введите текущий пароль.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите новый пароль.")]
    [StringLength(128, MinimumLength = 10,
        ErrorMessage = "Пароль должен содержать от 10 до 128 символов.")]
    [RegularExpression(
        @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d)(?=.*[^\p{L}\d\s]).+$",
        ErrorMessage = "Пароль должен содержать заглавную и строчную буквы, цифру и специальный символ.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Повторите новый пароль.")]
    [Compare(nameof(NewPassword),
        ErrorMessage = "Пароли не совпадают.")]
    public string RepeatPassword { get; set; } = string.Empty;
}