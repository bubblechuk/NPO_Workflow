namespace NPO_Workflow.DAL.Models;

public class User
{
    public int Id  { get; set; }
    public string UserName { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public int TokenVersion { get; set; } = 0;
    public string PasswordHash { get; set; } = null!;
    public int RoleId { get; set; }
    public bool IsActive { get; set; }

    public Role Role { get; set; } = null!;
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}