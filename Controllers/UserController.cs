using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.ViewModels;

namespace TechShop.Controllers;

public class UsersController : Controller
{
    private readonly TechShopContext _context;

    public UsersController(TechShopContext context) => _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Users.Include(u => u.Role).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u =>
                EF.Functions.ILike(u.FullName, $"%{search}%") ||
                EF.Functions.ILike(u.Email, $"%{search}%"));

        ViewBag.Search = search;
        return View(await query.OrderBy(u => u.FullName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateRolesAsync();
        return View(new UserFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateRolesAsync(model.RoleId);
            return View(model);
        }

        var user = new User
        {
            RoleId = model.RoleId,
            Email = model.Email.Trim().ToLowerInvariant(),
            FullName = model.FullName.Trim(),
            Phone = model.Phone,
            PasswordHash = model.PasswordHash,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Пользователь «{user.FullName}» добавлен";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Email), "Email уже зарегистрирован");
            await PopulateRolesAsync(model.RoleId);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        await PopulateRolesAsync(user.RoleId);
        return View(new UserFormViewModel
        {
            Id = user.Id,
            RoleId = user.RoleId,
            Email = user.Email,
            FullName = user.FullName,
            Phone = user.Phone,
            PasswordHash = user.PasswordHash
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateRolesAsync(model.RoleId);
            return View(model);
        }

        user.RoleId = model.RoleId;
        user.Email = model.Email.Trim().ToLowerInvariant();
        user.FullName = model.FullName.Trim();
        user.Phone = model.Phone;

        try
        {
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Пользователь «{user.FullName}» обновлён";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Email), "Email уже зарегистрирован");
            await PopulateRolesAsync(model.RoleId);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        try
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Пользователь «{user.FullName}» удалён";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Не удаётся удалить пользователя: есть заказы";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateRolesAsync(int? selectedId = null)
    {
        ViewBag.Roles = new SelectList(
            await _context.Roles.OrderBy(r => r.Name).ToListAsync(),
            "Id", "Name", selectedId);
    }
}