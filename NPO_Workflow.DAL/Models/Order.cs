namespace NPO_Workflow.DAL.Models;

public class Order
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateOnly? StartDate  { get; set; }
    public DateOnly? EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public int StatusId { get; set; }

    public OrderStatus OrderStatus { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails = new List<OrderDetail>();
}