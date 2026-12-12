using Microsoft.EntityFrameworkCore;
using NPO_Workflow.Auth;
using NPO_Workflow.DAL;
using NPO_Workflow.DAL.Models;
using NPO_Workflow.DAL.Services;

namespace NPO_Workflow.Services;

public static class DbSeeder
{
    public static async Task SeedAsync(
        NPOContext context,
        IConfiguration configuration,
        IPasswordHasher passwordHasher,
        ILogger logger)
    {

        await context.Database.MigrateAsync();

        var seedUsers = configuration.GetSection("SeedUsers").Get<List<SeedUser>>() ?? new List<SeedUser>();
        if (seedUsers.Count == 0)
        {
            logger.LogWarning("Секция SeedUsers не заполнена – учётные записи не создавались.");
            return;
        }

        foreach (var seed in seedUsers)
        {
            if (string.IsNullOrWhiteSpace(seed.UserName) || string.IsNullOrWhiteSpace(seed.Password))
            {
                continue;
            }

            var exists = await context.Users.AnyAsync(u => u.UserName == seed.UserName);
            if (exists)
            {
                continue;
            }

            context.Users.Add(new User
            {
                UserName = seed.UserName,
                FullName = string.IsNullOrWhiteSpace(seed.FullName) ? seed.UserName : seed.FullName,
                PasswordHash = passwordHasher.HashPassword(seed.Password),
                Role = seed.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });

            logger.LogInformation("Создана учётная запись {UserName} с ролью {Role}.", seed.UserName, seed.Role);
        }

        await context.SaveChangesAsync();
    }
}
