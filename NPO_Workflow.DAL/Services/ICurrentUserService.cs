namespace NPO_Workflow.DAL.Services
{
    public interface ICurrentUserService
    {
        string UserName { get; set; }
        string FullName { get; set; }
        string Role { get; set; }
        string? RequestPath { get; set; }
    }
}