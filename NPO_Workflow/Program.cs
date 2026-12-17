using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using System.Text;
using NPO_Workflow.DAL;
using NPO_Workflow.DAL.Services;
using NPO_Workflow.Extensions;

var builder = WebApplication.CreateBuilder(args);
var jwtOptions = builder.Configuration.GetSection("Jwt");
builder.Services.AddDbContext<NPOContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")
    ));
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtOptions["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions["Key"]!)
            ),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["access_token"];
                return Task.CompletedTask;
            },


            OnTokenValidated = async context =>
            {
                var userIdClaim = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var tokenVersionClaim = context.Principal?.FindFirstValue("TokenVersion");

                if (!int.TryParse(userIdClaim, out var userId))
                {
                    context.Fail("Invalid user identifier");
                    return;
                }

                if (!int.TryParse(tokenVersionClaim, out var tokenVersion))
                {
                    context.Fail("Invalid token version");
                    return;
                }

                var dbContext = context.HttpContext.RequestServices
                    .GetRequiredService<NPOContext>();

                var user = await dbContext.Users
                    .AsNoTracking()
                    .Where(u =>
                        u.Id == userId &&
                        u.IsActive &&
                        u.TokenVersion == tokenVersion)
                    .Select(u => new
                    {
                        u.UserName,
                        u.FullName,
                        RoleName = u.Role.Name
                    })
                    .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

                if (user == null)
                {
                    context.Fail("User not found, inactive or token revoked");
                    return;
                }

                if (context.Principal?.Identity is not ClaimsIdentity identity)
                {
                    context.Fail("Invalid identity");
                    return;
                }

                foreach (var claim in identity.FindAll(ClaimTypes.Name).ToList())
                    identity.RemoveClaim(claim);

                foreach (var claim in identity.FindAll(ClaimTypes.Role).ToList())
                    identity.RemoveClaim(claim);

                foreach (var claim in identity.FindAll("FullName").ToList())
                    identity.RemoveClaim(claim);

                identity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));
                identity.AddClaim(new Claim("FullName", user.FullName));
                identity.AddClaim(new Claim(ClaimTypes.Role, user.RoleName));
            }

        };
    });
var app = builder.Build();
await DbInitializer.SeedAsync(app.Services);
if (!app.Environment.IsDevelopment())
{
    app.UsePathBase("/Account/Login");
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");
//app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.UseAuditLog();
app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
static bool IsAjaxRequest(HttpRequest request)
{
    if (string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
    {
        return true;
    }

    return request.Headers.Accept.Any(value =>
        value?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true);
}