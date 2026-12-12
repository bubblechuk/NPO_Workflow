namespace NPO_Workflow.DAL.Models;

public class Operation
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal PreparationDuration { get; set; }
    public decimal NominalDuration { get; set; }
    
    public ICollection<TechnologyOperation> TechnologyOperations { get; set; } = new List<TechnologyOperation>();
}