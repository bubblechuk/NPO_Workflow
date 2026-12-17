using System.ComponentModel.DataAnnotations;

namespace NPO_Workflow.ViewModels.Account;

public class ChangeFullNameViewModel
{
    [Required(ErrorMessage = "Введите ФИО.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "ФИО должно содержать от 2 до 100 символов.")]
    [RegularExpression(
        @"^[а-яА-ЯёЁa-zA-Z\s-]+$",
        ErrorMessage = "Допускаются только кириллические и латинские буквы, пробелы и дефисы.")]
    public string FullName { get; set; } = string.Empty;
}