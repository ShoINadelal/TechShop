using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;

namespace TechShop.Controllers;

public class HomeController : Controller
{
    private readonly TechShopContext _context;

    public HomeController(TechShopContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewBag.ProductsCount = await _context.Products.CountAsync();
        ViewBag.CategoriesCount = await _context.Categories.CountAsync();
        ViewBag.UsersCount = await _context.Users.CountAsync();
        ViewBag.OrdersCount = await _context.Orders.CountAsync();
        ViewBag.ReviewsCount = await _context.Reviews.CountAsync();
        return View();
    }
}