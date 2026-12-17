using NPO_Workflow.DAL.Models;

public interface IJwtService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(User user);
}