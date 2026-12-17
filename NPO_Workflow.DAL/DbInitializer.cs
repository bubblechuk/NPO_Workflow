using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NPO_Workflow.DAL.Models;
using NPO_Workflow.DAL.Services;

namespace NPO_Workflow.DAL;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<NPOContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var roles = new[]
        {
            new Role { Name = "admin", DisplayName = "Администратор" },
            new Role { Name = "director", DisplayName = "Директор" },
            new Role { Name = "technologist", DisplayName = "Технолог" },
            new Role { Name = "estimator", DisplayName = "Нормировщик" }
        };

        foreach (var role in roles)
        {
            if (!await context.Roles.AnyAsync(r => r.Name == role.Name))
            {
                context.Roles.Add(role);
            }
        }

        await context.SaveChangesAsync();

        if (!await context.Users.AnyAsync(u => u.UserName == "admin"))
        {
            var adminRole = await context.Roles
                .SingleAsync(r => r.Name == "admin");

            context.Users.Add(new User
            {
                UserName = "admin",
                FullName = "Администратор",
                PasswordHash = passwordHasher.HashPassword("admin123"),
                RoleId = adminRole.Id,
                IsActive = true
            });

            await context.SaveChangesAsync();
        }
    }
}