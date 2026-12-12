namespace NPO_Workflow.DAL.Models;

public class ArchivedOrder
{
    public int OrderId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime ArchivedAt { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public string StatusName { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; } 
}