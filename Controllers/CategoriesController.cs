using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.ViewModels;

namespace TechShop.Controllers;

public class CategoriesController : Controller
{
    private readonly TechShopContext _context;

    public CategoriesController(TechShopContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .Include(c => c.Parent)
            .Include(c => c.InverseParent)
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateParentsAsync();
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateParentsAsync(model.ParentId);
            return View(model);
        }

        var category = new Category { Name = model.Name.Trim(), ParentId = model.ParentId };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Категория «{category.Name}» добавлена";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        await PopulateParentsAsync(category.ParentId, excludeId: id);
        return View(new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            ParentId = category.ParentId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        if (model.ParentId == id)
            ModelState.AddModelError(nameof(model.ParentId), "Категория не может быть родителем сама себе");

        if (!ModelState.IsValid)
        {
            await PopulateParentsAsync(model.ParentId, excludeId: id);
            return View(model);
        }

        category.Name = model.Name.Trim();
        category.ParentId = model.ParentId;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Категория «{category.Name}» обновлена";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        try
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Категория «{category.Name}» удалена";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Не удаётся удалить категорию: есть товары или подкатегории";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateParentsAsync(int? selectedId = null, int? excludeId = null)
    {
        var query = _context.Categories.AsQueryable();
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);

        ViewBag.Parents = new SelectList(
            await query.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", selectedId);
    }
}