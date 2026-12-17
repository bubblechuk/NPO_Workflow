using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NPO_Workflow.DAL;
using NPO_Workflow.DAL.Services;
using NPO_Workflow.ViewModels.Account;

namespace NPO_Workflow.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly NPOContext _context;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUser;

    public AccountController(NPOContext context, 
                                    IJwtService jwtService,
                                    IPasswordHasher passwordHasher,
                                    ICurrentUserService currentUser)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _currentUser = currentUser;
    }

    [Authorize]
    public IActionResult Index()
    {
        var model = new AccountViewModel
        {
            UserName = _currentUser.UserName,
            FullName = _currentUser.FullName,
            RoleName = _currentUser.Role
        };

        return View(model);
    }
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var userName = model.UserName.Trim();
        var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u =>
            u.UserName.ToLower() == userName.ToLower() && u.IsActive, cancellationToken);

        if (user == null || !_passwordHasher.VerifyPassword(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            return View(model);
        }

        var (token, expiresAtUtc) = _jwtService.GenerateToken(user);
        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = expiresAtUtc,
            Path = "/"
        });
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeFullName(
        [Bind(Prefix = "FullNameForm")] ChangeFullNameViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View("Index", await GetAccountViewModel(cancellationToken));

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
            return NotFound();

        user.FullName = model.FullName.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = "ФИО успешно изменено.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        [Bind(Prefix = "PasswordForm")] ChangePasswordViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View("Index", await GetAccountViewModel(cancellationToken));

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
            return NotFound();

        if (!_passwordHasher.VerifyPassword(model.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError(
                "PasswordForm.CurrentPassword",
                "Текущий пароль указан неверно.");

            return View("Index", await GetAccountViewModel(cancellationToken));
        }

        user.PasswordHash = _passwordHasher.HashPassword(model.NewPassword);
        user.TokenVersion++;

        await _context.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = "Пароль успешно изменён.";

        return RedirectToAction(nameof(Index));
    }
    private async Task<AccountViewModel> GetAccountViewModel(
        CancellationToken cancellationToken)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _context.Users
            .Include(u => u.Role)
            .FirstAsync(u => u.Id == userId, cancellationToken);

        return new AccountViewModel
        {
            UserName = user.UserName,
            FullName = user.FullName,
            RoleName = user.Role.Name,
            FullNameForm = new ChangeFullNameViewModel
            {
                FullName = user.FullName
            }
        };
    }
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("access_token", new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}