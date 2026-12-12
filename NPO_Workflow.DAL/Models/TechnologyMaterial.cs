namespace NPO_Workflow.DAL.Models;

public class TechnologyMaterial
{
    public int Id { get; set; }
    public int ProductTechnologyId { get; set; }
    public int PartId { get; set; }
    public decimal Quantity { get; set; }

    public ProductTechnology ProductTechnology { get; set; } = null!;
    public Part Part { get; set; } = null!;
}