namespace NPO_Workflow.DAL.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int ProductTypeId { get; set; }
    public int UnitId { get; set; }

    public ProductType ProductType { get; set; } = null!;
    public Unit Unit { get; set; } = null!;
    public ICollection<ProductTechnology> ProductTechnologies { get; set; } = new List<ProductTechnology>();
    public ICollection<ProductComponent> Components { get; set; } = new List<ProductComponent>();
    public ICollection<ProductComponent> UsedInProducts { get; set; } = new List<ProductComponent>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    
}