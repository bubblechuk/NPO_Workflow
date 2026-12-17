namespace NPO_Workflow.DAL.Models;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    
    public ICollection<User> Users { get; set; } = new List<User>();
}