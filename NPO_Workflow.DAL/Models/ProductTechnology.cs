namespace NPO_Workflow.DAL.Models;

public class ProductTechnology
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int TechnologyId { get; set; }

    public Technology Technology { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<TechnologyMaterial> TechnologyMaterials { get; set; } = new List<TechnologyMaterial>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}