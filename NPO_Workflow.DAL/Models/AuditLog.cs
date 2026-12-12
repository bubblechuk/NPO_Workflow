namespace NPO_Workflow.DAL.Models;

public class AuditLog
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; } = null!;
    public string? RequestPath { get; set; }
    public string? TableName { get; set; }
    public string? Changes { get; set; }
    
    public User User { get; set; } = null!;
}