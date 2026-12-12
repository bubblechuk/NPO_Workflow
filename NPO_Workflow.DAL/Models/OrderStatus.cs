namespace NPO_Workflow.DAL.Models;

public class OrderStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Order> Orders = new List<Order>();
}