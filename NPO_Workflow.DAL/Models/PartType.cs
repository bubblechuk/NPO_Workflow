namespace NPO_Workflow.DAL.Models;

public class PartType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    
    public ICollection<Part> Parts { get; set; } = new List<Part>();
}