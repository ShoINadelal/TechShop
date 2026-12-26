using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.ViewModels.Reviews;

namespace TechShop.Controllers;

public class ReviewsController : Controller
{
    private readonly TechShopContext _context;

    public ReviewsController(TechShopContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var reviews = await _context.Reviews
            .Include(r => r.Product)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(reviews);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateSelectListsAsync();
        return View(new ReviewFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(model.ProductId, model.UserId);
            return View(model);
        }

        var review = new Review
        {
            ProductId = model.ProductId,
            UserId = model.UserId,
            Rating = model.Rating,
            Comment = model.Comment,
            CreatedAt = DateTime.Now
        };

        try
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Отзыв добавлен";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Пользователь уже оставил отзыв на этот товар");
            await PopulateSelectListsAsync(model.ProductId, model.UserId);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        await PopulateSelectListsAsync(review.ProductId, review.UserId);
        return View(new ReviewFormViewModel
        {
            Id = review.Id,
            ProductId = review.ProductId,
            UserId = review.UserId,
            Rating = review.Rating,
            Comment = review.Comment
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync(model.ProductId, model.UserId);
            return View(model);
        }

        review.Rating = model.Rating;
        review.Comment = model.Comment;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Отзыв обновлён";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Отзыв удалён";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelectListsAsync(int? productId = null, int? userId = null)
    {
        ViewBag.Products = new SelectList(
            await _context.Products.OrderBy(p => p.Name).ToListAsync(),
            "Id", "Name", productId);
        ViewBag.Users = new SelectList(
            await _context.Users.OrderBy(u => u.FullName).ToListAsync(),
            "Id", "FullName", userId);
    }
}