namespace NPO_Workflow.ViewModels.Admin;

public class AuditLogViewModel
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? RequestPath { get; set; }
    public string? TableName { get; set; }
    public string? Changes { get; set; }
}