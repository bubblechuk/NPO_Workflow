using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace NPO_Workflow.ViewModels.Admin;

public class ModifyUserViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите логин")]
    [StringLength(50, ErrorMessage = "Логин не должен превышать 50 символов")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите ФИО")]
    [StringLength(150, ErrorMessage = "ФИО не должно превышать 150 символов")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите роль")]
    public int? RoleId { get; set; }

    public List<SelectListItem> Roles { get; set; } = new();
}