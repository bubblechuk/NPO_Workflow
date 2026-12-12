namespace NPO_Workflow.DAL.Models;

public class WorkingDay
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public decimal Hours { get; set; }
}