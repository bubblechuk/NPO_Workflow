namespace NPO_Workflow.DAL.Models;

public class TechnologyOperation
{
    public int Id { get; set; }
    public int TechnologyId { get; set; }
    public int OperationId { get; set; }
    public int SequenceNumber { get; set; }
    public decimal PreparationDuration { get; set; }
    public decimal Duration { get; set; }

    public Operation Operation { get; set; } = null!;
    public Technology Technology { get; set; } = null!;
}