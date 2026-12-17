namespace NPO_Workflow.ViewModels.Account;

public class AccountViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;

    public ChangeFullNameViewModel FullNameForm { get; set; } = new();
    public ChangePasswordViewModel PasswordForm { get; set; } = new();
}