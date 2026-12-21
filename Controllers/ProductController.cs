using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.ViewModels;

namespace TechShop.Controllers;

public class ProductsController : Controller
{
    private readonly TechShopContext _context;

    public ProductsController(TechShopContext context) => _context = context;

    public async Task<IActionResult> Index(string? search, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{search}%"));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Categories = new SelectList(
            await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", categoryId);

        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();
        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateSelectListsAsync();
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(model.CategoryId, model.BrandId, model.SupplierId);
            return View(model);
        }

        var product = new Product
        {
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            SupplierId = model.SupplierId,
            Sku = model.Sku.Trim(),
            Name = model.Name.Trim(),
            Description = model.Description,
            Price = model.Price,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Товар «{product.Name}» добавлен";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        await PopulateSelectListsAsync(product.CategoryId, product.BrandId, product.SupplierId);

        return View(new ProductFormViewModel
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            SupplierId = product.SupplierId,
            Sku = product.Sku,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(model.CategoryId, model.BrandId, model.SupplierId);
            return View(model);
        }

        product.CategoryId = model.CategoryId;
        product.BrandId = model.BrandId;
        product.SupplierId = model.SupplierId;
        product.Sku = model.Sku.Trim();
        product.Name = model.Name.Trim();
        product.Description = model.Description;
        product.Price = model.Price;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Товар «{product.Name}» обновлён";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        try
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Товар «{product.Name}» удалён";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Не удаётся удалить товар: он используется в заказах";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectListsAsync(int? categoryId = null, int? brandId = null, int? supplierId = null)
    {
        ViewBag.Categories = new SelectList(
            await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", categoryId);
        ViewBag.Brands = new SelectList(
            await _context.Brands.OrderBy(b => b.Name).ToListAsync(),
            "Id", "Name", brandId);
        ViewBag.Suppliers = new SelectList(
            await _context.Suppliers.OrderBy(s => s.Name).ToListAsync(),
            "Id", "Name", supplierId);
    }
}