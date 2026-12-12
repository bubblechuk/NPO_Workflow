namespace NPO_Workflow.DAL.Models;

public class Technology
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    
    public ICollection<TechnologyOperation>  TechnologyOperations { get; set; } = new List<TechnologyOperation>();
    public ICollection<ProductTechnology> ProductTechnologies { get; set; } = new List<ProductTechnology>();
}