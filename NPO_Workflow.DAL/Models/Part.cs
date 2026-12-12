namespace NPO_Workflow.DAL.Models;

public class Part
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? Material { get; set; }
    public string? Dimensions { get; set; }
    public int UnitId { get; set; }
    public int PartTypeId { get; set; }

    public Unit Unit { get; set; } = null!;
    public PartType PartType { get; set; } = null!;
    public ICollection<TechnologyMaterial> TechnologyMaterials { get; set;} =  new List<TechnologyMaterial>();
}