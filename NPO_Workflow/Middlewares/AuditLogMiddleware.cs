using System.Security.Claims;
using NPO_Workflow.DAL.Services;

namespace NPO_Workflow.Middlewares
{
    public class AuditLogMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditLogMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ICurrentUserService currentUser)
        {
            var isAuthenticated = context.User.Identity?.IsAuthenticated == true;

            currentUser.UserName = isAuthenticated
                ? context.User.FindFirstValue(ClaimTypes.Name) ?? "Unknown"
                : "Anonymous";

            currentUser.FullName = isAuthenticated
                ? context.User.FindFirstValue("FullName") ?? string.Empty
                : string.Empty;

            currentUser.Role = isAuthenticated
                ? context.User.FindFirstValue(ClaimTypes.Role) ?? string.Empty
                : string.Empty;

            currentUser.RequestPath = context.Request.Path;

            await _next(context);
        }
    }
}