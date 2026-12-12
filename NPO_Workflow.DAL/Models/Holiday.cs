namespace NPO_Workflow.DAL.Models;

public class Holiday
{
    public int Id { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public string Name { get; set; } = null!;
}