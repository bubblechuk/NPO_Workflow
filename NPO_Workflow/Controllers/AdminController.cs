
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NPO_Workflow.DAL;
using NPO_Workflow.DAL.Models;
using NPO_Workflow.DAL.Services;
using NPO_Workflow.Extensions;
using NPO_Workflow.ViewModels;
using NPO_Workflow.ViewModels.Admin;

namespace NPO_Workflow.Controllers;

[Authorize(Roles="admin")]
public class AdminController : Controller
{
    private readonly NPOContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public AdminController(NPOContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        int page = 1,
        string sortBy = "Id",
        bool? sortOrder = false)
    {
        const int pageSize = 12;

        if (page < 1)
            page = 1;

        var allowedSortColumns = new[]
        {
            "Id",
            "FullName",
            "UserName",
            "RoleName",
            "IsActive"
        };

        if (!allowedSortColumns.Contains(sortBy))
            sortBy = "Id";

        var query = _context.Users
            .AsNoTracking()
            .Select(user => new UserListViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                RoleName = user.Role.DisplayName,
                IsActive = user.IsActive
            });

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchQuery = search.Trim().ToLower();

            query = query.Where(user =>
                user.UserName.ToLower().Contains(searchQuery) ||
                user.FullName.ToLower().Contains(searchQuery) ||
                user.RoleName.ToLower().Contains(searchQuery));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        if (totalPages > 0 && page > totalPages)
            page = totalPages;

        var users = await query
            .OrderByDynamic(sortBy, sortOrder ?? true)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;
        ViewBag.SearchQuery = search;
        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        ViewBag.Columns = new List<SortColumn>
        {
            new() { Key = "Id", Label = "ID" },
            new() { Key = "FullName", Label = "ФИО" },
            new() { Key = "UserName", Label = "Логин" },
            new() { Key = "RoleName", Label = "Роль" },
            new() { Key = "IsActive", Label = "Статус" }
        };

        return View(users);
    }
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new CreateUserViewModel
        {
            Roles = await GetRolesAsync(cancellationToken)
        };

        return PartialView("_CreatePartial", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateUserViewModel model,
        CancellationToken cancellationToken)
    {
        model.UserName = model.UserName?.Trim() ?? string.Empty;
        model.FullName = model.FullName?.Trim() ?? string.Empty;

        if (await _context.Users.AnyAsync(
                u => u.UserName.ToLower() == model.UserName.ToLower(),
                cancellationToken))
        {
            ModelState.AddModelError(nameof(model.UserName), "Пользователь с таким логином уже существует.");
        }

        if (model.RoleId.HasValue &&
            !await _context.Roles.AnyAsync(r => r.Id == model.RoleId, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.RoleId), "Выбранная роль не существует.");
        }

        if (!ModelState.IsValid)
        {
            model.Roles = await GetRolesAsync(cancellationToken);
            return PartialView("_CreatePartial", model);
        }

        var user = new User
        {
            UserName = model.UserName,
            FullName = model.FullName,
            PasswordHash = _passwordHasher.HashPassword(model.Password),
            RoleId = model.RoleId!.Value,
            IsActive = true,
            TokenVersion = 0
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> Modify(int id, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
            return NotFound();

        var model = new ModifyUserViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            FullName = user.FullName,
            RoleId = user.RoleId,
            Roles = await GetRolesAsync(cancellationToken)
        };

        return PartialView("_ModifyPartial", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Modify(
        ModifyUserViewModel model,
        CancellationToken cancellationToken)
    {
        model.UserName = model.UserName?.Trim() ?? string.Empty;
        model.FullName = model.FullName?.Trim() ?? string.Empty;

        if (await _context.Users.AnyAsync(
                u => u.Id != model.Id &&
                     u.UserName.ToLower() == model.UserName.ToLower(),
                cancellationToken))
        {
            ModelState.AddModelError(nameof(model.UserName), "Пользователь с таким логином уже существует.");
        }

        if (model.RoleId.HasValue &&
            !await _context.Roles.AnyAsync(r => r.Id == model.RoleId, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.RoleId), "Выбранная роль не существует.");
        }

        if (!ModelState.IsValid)
        {
            model.Roles = await GetRolesAsync(cancellationToken);
            return PartialView("_ModifyPartial", model);
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == model.Id, cancellationToken);

        if (user == null)
            return NotFound();

        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (user.Id == currentUserId && model.RoleId != user.RoleId)
        {
            ModelState.AddModelError(string.Empty, "Нельзя изменить собственную роль.");

            model.Roles = await GetRolesAsync(cancellationToken);
            return PartialView("_ModifyPartial", model);
        }

        user.UserName = model.UserName;
        user.FullName = model.FullName;
        user.RoleId = model.RoleId!.Value;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    [HttpGet]
    public IActionResult ChangePassword(int id)
    {
        return PartialView("_ChangePasswordPartial", new ChangeUserPasswordViewModel
        {
            Id = id
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        ChangeUserPasswordViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return PartialView("_ChangePasswordPartial", model);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == model.Id, cancellationToken);

        if (user == null)
            return NotFound();

        user.PasswordHash = _passwordHasher.HashPassword(model.Password);
        user.TokenVersion++;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok();
    }
    [HttpGet]
    public async Task<IActionResult> ToggleActive(int id, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
            return NotFound();

        return PartialView("_ToggleActivePartial", new ToggleUserActiveViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            FullName = user.FullName,
            IsActive = user.IsActive
        });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(
        ToggleUserActiveViewModel model,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == model.Id, cancellationToken);

        if (user == null)
            return NotFound();

        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (user.Id == currentUserId)
            return BadRequest("Нельзя заблокировать или разблокировать самого себя.");

        user.IsActive = !user.IsActive;
        user.TokenVersion++;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok();
    }

    private async Task<List<SelectListItem>> GetRolesAsync(CancellationToken cancellationToken)
    {
        return await _context.Roles
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.DisplayName
            })
            .ToListAsync(cancellationToken);
    }
    [HttpGet]
    public async Task<IActionResult> AuditLog(
        string? search,
        int page = 1,
        string sortBy = "CreatedAt",
        bool? sortOrder = true)
    {
        const int pageSize = 10;

        if (page < 1)
            page = 1;

        var query = _context.AuditLogs
            .AsNoTracking()
            .Select(log => new AuditLogViewModel
            {
                Id = log.Id,
                CreatedAt = log.CreatedAt,
                UserId = log.UserId,
                UserName = log.User.UserName,
                FullName = log.User.FullName,
                Action = log.Action,
                RequestPath = log.RequestPath,
                TableName = log.TableName,
                Changes = log.Changes
            });

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.Trim().ToLower();

            query = query.Where(log =>
                log.UserName.ToLower().Contains(searchLower) ||
                log.FullName.ToLower().Contains(searchLower) ||
                log.Action.ToLower().Contains(searchLower) ||
                (log.RequestPath != null && log.RequestPath.ToLower().Contains(searchLower)) ||
                (log.TableName != null && log.TableName.ToLower().Contains(searchLower)) ||
                (log.Changes != null && log.Changes.ToLower().Contains(searchLower))
            );
        }

        int totalItems = await query.CountAsync();
        int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

        if (totalPages < 1)
            totalPages = 1;

        var items = await query
            .OrderByDynamic(sortBy, sortOrder ?? true)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.SearchQuery = search;
        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        ViewBag.TotalItems = totalItems;
        ViewBag.PageSize = pageSize;
        ViewBag.Columns = new List<SortColumn>
        {
            new() { Key = "Id", Label = "ID" },
            new() { Key = "CreatedAt", Label = "Дата и время" },
            new() { Key = "UserName", Label = "Пользователь" },
            new() { Key = "Action", Label = "Действие" },
            new() { Key = "RequestPath", Label = "Путь запроса" },
            new() { Key = "TableName", Label = "Таблица" }
        };

        return View(items);
    }
}
