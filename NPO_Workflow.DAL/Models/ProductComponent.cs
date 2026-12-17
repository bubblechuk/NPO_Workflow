namespace NPO_Workflow.DAL.Models;

public class ProductComponent
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int ProductTechnologyId { get; set; }
    public int ChildProductId { get; set; }
    public int Quantity { get; set; }
    
    public Product Product { get; set; } = null!;
    public Product ChildProduct { get; set; } = null!;
    public ProductTechnology ProductTechnology { get; set; } = null!;
}