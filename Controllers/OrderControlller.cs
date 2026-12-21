using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.ViewModels;

namespace TechShop.Controllers;

public class OrdersController : Controller
{
    private readonly TechShopContext _context;

    public OrdersController(TechShopContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Address)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Address)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        return View(order);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateSelectListsAsync();
        return View(new OrderFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderFormViewModel model)
    {
        model.Items = model.Items
            .Where(i => i.ProductId > 0 && i.Quantity > 0)
            .ToList();

        if (model.Items.Count == 0)
            ModelState.AddModelError(string.Empty, "Добавьте хотя бы одну позицию в заказ");

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(model.UserId, model.AddressId);
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new Order
            {
                UserId = model.UserId,
                AddressId = model.AddressId,
                Status = "NEW",
                CreatedAt = DateTime.UtcNow,
                TotalAmount = 0
            };

            foreach (var item in model.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Товар с ID {item.ProductId} не найден");

                var stock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.ProductId == item.ProductId && s.Quantity >= item.Quantity);

                if (stock == null)
                    throw new InvalidOperationException($"Недостаточно товара «{product.Name}» на складе");

                stock.Quantity -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                order.TotalAmount += product.Price * item.Quantity;
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = $"Заказ №{order.Id} оформлен на сумму {order.TotalAmount:N0} ₽";
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateSelectListsAsync(model.UserId, model.AddressId);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Заказ №{id} удалён";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectListsAsync(int? userId = null, int? addressId = null)
    {
        ViewBag.Users = new SelectList(
            await _context.Users.OrderBy(u => u.FullName).ToListAsync(),
            "Id", "FullName", userId);

        var addresses = await _context.Addresses
            .OrderBy(a => a.City).ThenBy(a => a.Street)
            .Select(a => new { a.Id, Full = a.City + ", " + a.Street + ", д. " + a.Building })
            .ToListAsync();
        ViewBag.Addresses = new SelectList(addresses, "Id", "Full", addressId);

        var products = await _context.Products
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, Title = p.Name + " — " + p.Price + " ₽" })
            .ToListAsync();
        ViewBag.Products = new SelectList(products, "Id", "Title");
    }
}