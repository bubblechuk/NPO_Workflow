namespace NPO_Workflow.DAL.Models;

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Symbol { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Part> Parts { get; set; } = new List<Part>();
}