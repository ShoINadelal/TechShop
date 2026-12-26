using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.Security;
using TechShop.ViewModels.Orders;

namespace TechShop.Controllers;

[Authorize(Roles = AppRoles.Staff)]
public class OrdersController(TechShopContext context) : Controller
{
    private readonly TechShopContext _context = context;

    public async Task<IActionResult> Index(string? search, string? status)
    {
        var ordersQuery = _context.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var pattern = $"%{term}%";

            if (int.TryParse(term, out var orderId))
            {
                ordersQuery = ordersQuery.Where(o =>
                    o.Id == orderId ||
                    EF.Functions.ILike(o.User.FullName, pattern) ||
                    EF.Functions.ILike(o.User.Email, pattern));
            }
            else
            {
                ordersQuery = ordersQuery.Where(o =>
                    EF.Functions.ILike(o.User.FullName, pattern) ||
                    EF.Functions.ILike(o.User.Email, pattern));
            }
        }

        var statusFilter = status?.Trim();
        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var normalizedStatus = statusFilter.ToUpper();
            ordersQuery = ordersQuery.Where(o => o.Status.ToUpper() == normalizedStatus);
        }

        var rawOrders = await ordersQuery
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Select(o => new
            {
                o.Id,
                o.CreatedAt,
                CustomerName = o.User.FullName,
                CustomerEmail = o.User.Email,
                o.Address.City,
                o.Address.Street,
                o.Address.Building,
                o.Address.Apartment,
                o.Status,
                o.TotalAmount,
                PositionsCount = o.OrderItems.Count(),
                ItemsCount = o.OrderItems.Sum(i => (int?)i.Quantity) ?? 0,
                PaymentsCount = o.Payments.Count(),
                LastPaymentStatus = o.Payments
                    .OrderByDescending(p => p.Id)
                    .Select(p => p.Status)
                    .FirstOrDefault()
            })
            .ToListAsync();

        var orders = rawOrders
            .Select(o => new OrderSummaryRow
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                CustomerName = o.CustomerName,
                CustomerEmail = o.CustomerEmail,
                City = o.City,
                Street = o.Street,
                Building = o.Building,
                Apartment = o.Apartment,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                PositionsCount = o.PositionsCount,
                ItemsCount = o.ItemsCount,
                PaymentsCount = o.PaymentsCount,
                LastPaymentStatus = o.LastPaymentStatus
            })
            .ToList();

        var statusCounts = await _context.Orders
            .AsNoTracking()
            .GroupBy(o => o.Status.ToUpper())
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var totalOrders = await _context.Orders.CountAsync();
        var totalAmount = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var knownStatuses = new (string Code, string Name)[]
        {
            ("NEW", "Новый"),
            ("PROCESSING", "В обработке"),
            ("PAID", "Оплачен"),
            ("SHIPPED", "Отправлен"),
            ("DELIVERED", "Доставлен"),
            ("CANCELLED", "Отменён")
        };

        var countsByStatus = statusCounts.ToDictionary(
            x => x.Status ?? string.Empty,
            x => x.Count,
            StringComparer.OrdinalIgnoreCase);

        var statusOptions = knownStatuses
            .Select(s => new OrderStatusOption
            {
                Code = s.Code,
                Name = s.Name,
                Count = countsByStatus.TryGetValue(s.Code, out var count) ? count : 0
            })
            .ToList();

        foreach (var extra in statusCounts)
        {
            if (string.IsNullOrWhiteSpace(extra.Status) ||
                statusOptions.Any(s => string.Equals(s.Code, extra.Status, StringComparison.OrdinalIgnoreCase)))
                continue;

            statusOptions.Add(new OrderStatusOption
            {
                Code = extra.Status,
                Name = extra.Status,
                Count = extra.Count
            });
        }

        var activeOrders = statusCounts
            .Where(s => !string.Equals(s.Status, "DELIVERED", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(s.Status, "CANCELLED", StringComparison.OrdinalIgnoreCase))
            .Sum(s => s.Count);

        var model = new OrdersIndexViewModel
        {
            Orders = orders,
            Search = search,
            StatusFilter = statusFilter,
            TotalOrders = totalOrders,
            TotalAmount = totalAmount,
            ActiveOrders = activeOrders,
            Statuses = statusOptions
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(o => o.User)
            .Include(o => o.Address)
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        return View(order);
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    public async Task<IActionResult> Create()
    {
        await PopulateSelectListsAsync();
        return View(new OrderFormViewModel());
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.AdminOrManager)]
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
                CreatedAt = DateTime.Now,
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
    [Authorize(Roles = AppRoles.AdminOrManager)]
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