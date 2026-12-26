using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.Security;
using TechShop.ViewModels.Categories;
using TechShop.ViewModels.Shared;

namespace TechShop.Controllers;

[Authorize(Roles = AppRoles.AdminOrManager)]
public class CategoriesController(TechShopContext context) : Controller
{
    private readonly TechShopContext _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var categories = await _context.Categories.AsNoTracking().ToListAsync();
        var productsByCategory = await _context.Products.AsNoTracking()
            .GroupBy(p => p.CategoryId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var byId = categories.ToDictionary(c => c.Id);
        var childrenByParent = categories
            .GroupBy(c => c.ParentId ?? 0)
            .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name).ToList());

        int SubtreeProductCount(int id, HashSet<int>? visited = null)
        {
            visited ??= new HashSet<int>();
            if (!visited.Add(id)) return 0;

            var total = productsByCategory.GetValueOrDefault(id);
            if (childrenByParent.TryGetValue(id, out var children))
                total += children.Sum(c => SubtreeProductCount(c.Id, visited));
            return total;
        }

        string BuildPath(Category category)
        {
            var parts = new List<string>();
            var visited = new HashSet<int>();
            Category? current = category;
            while (current != null && visited.Add(current.Id))
            {
                parts.Add(current.Name);
                current = current.ParentId.HasValue && byId.TryGetValue(current.ParentId.Value, out var parent)
                    ? parent
                    : null;
            }
            parts.Reverse();
            return string.Join(" → ", parts);
        }

        var rows = new List<CategoryRowViewModel>();
        void AddRows(int parentKey, int depth)
        {
            if (!childrenByParent.TryGetValue(parentKey, out var children)) return;

            foreach (var category in children)
            {
                rows.Add(new CategoryRowViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    ParentId = category.ParentId,
                    ParentName = category.ParentId.HasValue && byId.TryGetValue(category.ParentId.Value, out var parent)
                        ? parent.Name
                        : null,
                    Path = BuildPath(category),
                    Depth = depth,
                    DirectProductCount = productsByCategory.GetValueOrDefault(category.Id),
                    TotalProductCount = SubtreeProductCount(category.Id),
                    ChildrenCount = childrenByParent.TryGetValue(category.Id, out var ownChildren)
                        ? ownChildren.Count
                        : 0
                });
                AddRows(category.Id, depth + 1);
            }
        }
        AddRows(0, 0);

        var searchTerm = search?.Trim();
        var visibleRows = string.IsNullOrWhiteSpace(searchTerm)
            ? rows
            : rows.Where(r =>
                    r.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    r.Path.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

        var rootCount = categories.Count(c => !c.ParentId.HasValue);
        var model = new CategoryIndexViewModel
        {
            Categories = visibleRows,
            Search = searchTerm,
            TotalCategories = categories.Count,
            RootCategories = rootCount,
            Subcategories = categories.Count - rootCount,
            TotalProducts = productsByCategory.Values.Sum()
        };

        return View(model);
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
        if (!string.IsNullOrWhiteSpace(model.Name))
            model.Name = model.Name.Trim();

        if (await _context.Categories.AnyAsync(c => c.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "Категория с таким названием уже существует");

        if (!ModelState.IsValid)
        {
            await PopulateParentsAsync(model.ParentId);
            return View(model);
        }

        var category = new Category { Name = model.Name, ParentId = model.ParentId };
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

        if (!string.IsNullOrWhiteSpace(model.Name))
            model.Name = model.Name.Trim();

        if (await _context.Categories.AnyAsync(c => c.Id != id && c.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "Категория с таким названием уже существует");

        if (model.ParentId.HasValue)
        {
            var allCategories = await _context.Categories.AsNoTracking().ToListAsync();
            var subtreeIds = GetSubtreeIds(allCategories, id);
            if (subtreeIds.Contains(model.ParentId.Value))
                ModelState.AddModelError(nameof(model.ParentId), "Нельзя выбрать родительскую категорию внутри собственного поддерева");
        }

        if (!ModelState.IsValid)
        {
            await PopulateParentsAsync(model.ParentId, excludeId: id);
            return View(model);
        }

        category.Name = model.Name;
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

        if (await _context.Products.AnyAsync(p => p.CategoryId == id))
        {
            TempData["Error"] = $"Нельзя удалить категорию «{category.Name}»: в ней есть товары";
            return RedirectToAction(nameof(Index));
        }

        if (await _context.Categories.AnyAsync(c => c.ParentId == id))
        {
            TempData["Error"] = $"Нельзя удалить категорию «{category.Name}»: сначала перенесите или удалите подкатегории";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Категория «{category.Name}» удалена";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Не удаётся удалить категорию: она используется в каталоге";
        }

        return RedirectToAction(nameof(Index));
    }

    private static HashSet<int> GetSubtreeIds(List<Category> categories, int rootId)
    {
        var result = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(rootId);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!result.Add(current)) continue;
            foreach (var child in categories.Where(c => c.ParentId == current))
                queue.Enqueue(child.Id);
        }

        return result;
    }

    private async Task PopulateParentsAsync(int? selectedId = null, int? excludeId = null)
    {
        var categories = await _context.Categories.AsNoTracking().ToListAsync();

        var excludedIds = excludeId.HasValue
            ? GetSubtreeIds(categories, excludeId.Value)
            : new HashSet<int>();

        var childrenByParent = categories
            .GroupBy(c => c.ParentId ?? 0)
            .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name).ToList());

        var options = new List<LookupOption>();
        void AddOptions(int parentKey, int depth)
        {
            if (!childrenByParent.TryGetValue(parentKey, out var children)) return;

            foreach (var category in children)
            {
                if (excludedIds.Contains(category.Id)) continue;
                var prefix = depth == 0 ? string.Empty : string.Concat(Enumerable.Repeat("— ", depth));
                options.Add(new LookupOption { Id = category.Id, Name = prefix + category.Name });
                AddOptions(category.Id, depth + 1);
            }
        }
        AddOptions(0, 0);

        ViewBag.Parents = new SelectList(options, "Id", "Name", selectedId);
    }
}
