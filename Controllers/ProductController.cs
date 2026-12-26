using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TechShop.Data;
using TechShop.Models;
using TechShop.Security;
using TechShop.ViewModels.Categories;
using TechShop.ViewModels.Products;
using TechShop.ViewModels.Shared;

namespace TechShop.Controllers;

public class ProductsController(TechShopContext context) : Controller
{
    private const int PageSize = 12;
    private const int MaxImagesPerUpload = 6;
    private const int MaxImagesPerProduct = 10;
    private const long MaxImageSize = 5 * 1024 * 1024;

    private readonly TechShopContext _context = context;

    public async Task<IActionResult> Index(string? search, int? categoryId, int? brandId, int? supplierId,
        decimal? minPrice, decimal? maxPrice, bool? inStock, string? sort, int page = 1)
    {
        var categories = await _context.Categories.AsNoTracking().ToListAsync();
        var directCounts = await _context.Products.AsNoTracking()
            .GroupBy(p => p.CategoryId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var query = _context.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var escaped = EscapeLike(search.Trim());
            var pattern = $"%{escaped}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern, "\\") ||
                EF.Functions.ILike(p.Sku, pattern, "\\") ||
                EF.Functions.ILike(p.Brand.Name, pattern, "\\"));
        }

        if (categoryId.HasValue)
        {
            var categoryIds = GetCategorySubtreeIds(categories, categoryId.Value);
            query = query.Where(p => categoryIds.Contains(p.CategoryId));
        }

        if (brandId.HasValue)
            query = query.Where(p => p.BrandId == brandId.Value);

        if (supplierId.HasValue)
            query = query.Where(p => p.SupplierId == supplierId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (inStock == true)
            query = query.Where(p => p.Stocks.Any(s => s.Quantity > 0));
        else if (inStock == false)
            query = query.Where(p => !p.Stocks.Any(s => s.Quantity > 0));

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        var currentPage = Math.Clamp(page, 1, totalPages);

        var sortValue = sort switch
        {
            "price_asc" or "price_desc" or "new" or "rating" => sort,
            _ => "name"
        };

        query = sortValue switch
        {
            "price_asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Name),
            "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
            "new" => query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id),
            "rating" => query
                .OrderByDescending(p => p.Reviews.Average(r => (double?)r.Rating) ?? 0)
                .ThenBy(p => p.Name),
            _ => query.OrderBy(p => p.Name)
        };

        var products = await query
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .Select(p => new ProductCardViewModel
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category.Name,
                BrandName = p.Brand.Name,
                SupplierName = p.Supplier != null ? p.Supplier.Name : null,
                MainImageId = p.ProductImages
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.Id)
                    .Select(i => (int?)i.Id)
                    .FirstOrDefault(),
                AverageRating = p.Reviews.Average(r => (double?)r.Rating),
                ReviewsCount = p.Reviews.Count(),
                TotalStock = p.Stocks.Sum(s => (int?)s.Quantity) ?? 0,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        var childrenByParent = categories
            .GroupBy(c => c.ParentId ?? 0)
            .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name).ToList());

        int SubtreeCount(int id) =>
            directCounts.GetValueOrDefault(id) +
            (childrenByParent.TryGetValue(id, out var children) ? children.Sum(c => SubtreeCount(c.Id)) : 0);

        var categoryOptions = new List<CategoryFilterOption>();
        void AddCategoryTree(int parentKey, int depth)
        {
            if (!childrenByParent.TryGetValue(parentKey, out var children)) return;

            foreach (var category in children)
            {
                categoryOptions.Add(new CategoryFilterOption
                {
                    Id = category.Id,
                    Name = category.Name,
                    ParentId = category.ParentId,
                    Depth = depth,
                    ProductCount = SubtreeCount(category.Id)
                });
                AddCategoryTree(category.Id, depth + 1);
            }
        }
        AddCategoryTree(0, 0);

        var model = new ProductIndexViewModel
        {
            Products = products,
            Search = search,
            CategoryId = categoryId,
            BrandId = brandId,
            SupplierId = supplierId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            InStock = inStock,
            Sort = sortValue,
            Page = currentPage,
            PageSize = PageSize,
            TotalCount = totalCount,
            Categories = categoryOptions,
            Brands = await _context.Brands.AsNoTracking().OrderBy(b => b.Name)
                .Select(b => new LookupOption { Id = b.Id, Name = b.Name }).ToListAsync(),
            Suppliers = await _context.Suppliers.AsNoTracking().OrderBy(s => s.Name)
                .Select(s => new LookupOption { Id = s.Id, Name = s.Name }).ToListAsync()
        };

        return View(model);
    }

    private static List<int> GetCategorySubtreeIds(List<Category> categories, int rootId)
    {
        var result = new List<int>();
        if (categories.All(c => c.Id != rootId)) return result;

        var queue = new Queue<int>();
        queue.Enqueue(rootId);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (result.Contains(current)) continue;
            result.Add(current);
            foreach (var child in categories.Where(c => c.ParentId == current))
                queue.Enqueue(child.Id);
        }
        return result;
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .Include(p => p.ProductImages)
            .Include(p => p.Stocks)
                .ThenInclude(s => s.Warehouse)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        var reviews = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var averageRating = reviews.Count > 0 ? reviews.Average(r => (double)r.Rating) : (double?)null;

        var related = await _context.Products
            .AsNoTracking()
            .Where(p => p.Id != id && (p.CategoryId == product.CategoryId || p.BrandId == product.BrandId))
            .OrderByDescending(p => p.CategoryId == product.CategoryId)
            .ThenByDescending(p => p.Reviews.Average(r => (double?)r.Rating) ?? 0)
            .ThenBy(p => p.Name)
            .Take(4)
            .Select(p => new ProductCardViewModel
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category.Name,
                BrandName = p.Brand.Name,
                SupplierName = p.Supplier != null ? p.Supplier.Name : null,
                MainImageId = p.ProductImages
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.Id)
                    .Select(i => (int?)i.Id)
                    .FirstOrDefault(),
                AverageRating = p.Reviews.Average(r => (double?)r.Rating),
                ReviewsCount = p.Reviews.Count(),
                TotalStock = p.Stocks.Sum(s => (int?)s.Quantity) ?? 0,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        var model = new ProductDetailsViewModel
        {
            Product = product,
            Images = product.ProductImages
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.Id)
                .ToList(),
            Reviews = reviews,
            AverageRating = averageRating,
            ReviewsCount = reviews.Count,
            TotalStock = product.Stocks.Sum(s => s.Quantity),
            RelatedProducts = related
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Image(int id, int imageId)
    {
        var image = await _context.ProductImages
            .AsNoTracking()
            .Where(i => i.Id == imageId && i.ProductId == id)
            .Select(i => new { i.ImageData, i.MimeType })
            .FirstOrDefaultAsync();

        if (image == null) return NotFound();

        Response.Headers.CacheControl = "public,max-age=86400";
        return File(image.ImageData, string.IsNullOrWhiteSpace(image.MimeType)
            ? "application/octet-stream"
            : image.MimeType);
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    public async Task<IActionResult> Create()
    {
        await PopulateSelectListsAsync();
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        var uploaded = await ReadUploadedImagesAsync(model.ImageFiles);
        foreach (var error in uploaded.Errors)
            ModelState.AddModelError(string.Empty, error);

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
            CreatedAt = DateTime.Now
        };

        foreach (var image in uploaded.Images)
        {
            product.ProductImages.Add(new ProductImage
            {
                ImageData = image.Data,
                MimeType = image.MimeType,
                IsMain = !product.ProductImages.Any()
            });
        }

        try
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            ModelState.AddModelError(nameof(model.Sku), "Товар с таким артикулом (SKU) уже существует");
            await PopulateSelectListsAsync(model.CategoryId, model.BrandId, model.SupplierId);
            return View(model);
        }

        TempData["Success"] = $"Товар «{product.Name}» добавлен";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.Id == id);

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
            Price = product.Price,
            ExistingImages = MapImages(product.ProductImages)
        });
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var product = await _context.Products
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        var uploaded = await ReadUploadedImagesAsync(model.ImageFiles);
        foreach (var error in uploaded.Errors)
            ModelState.AddModelError(string.Empty, error);

        if (product.ProductImages.Count + uploaded.Images.Count > MaxImagesPerProduct)
        {
            ModelState.AddModelError(string.Empty,
                $"У товара может быть не более {MaxImagesPerProduct} изображений");
        }

        if (!ModelState.IsValid)
        {
            model.ExistingImages = MapImages(product.ProductImages);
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

        foreach (var image in uploaded.Images)
        {
            product.ProductImages.Add(new ProductImage
            {
                ProductId = product.Id,
                ImageData = image.Data,
                MimeType = image.MimeType,
                IsMain = !product.ProductImages.Any()
            });
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            ModelState.AddModelError(nameof(model.Sku), "Товар с таким артикулом (SKU) уже существует");
            model.ExistingImages = await _context.ProductImages.AsNoTracking()
                .Where(i => i.ProductId == id)
                .OrderByDescending(i => i.IsMain).ThenBy(i => i.Id)
                .Select(i => new ProductImageInfoViewModel { Id = i.Id, IsMain = i.IsMain, MimeType = i.MimeType })
                .ToListAsync();
            await PopulateSelectListsAsync(model.CategoryId, model.BrandId, model.SupplierId);
            return View(model);
        }

        TempData["Success"] = $"Товар «{product.Name}» обновлён";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMainImage(int id, int imageId)
    {
        var images = await _context.ProductImages
            .Where(i => i.ProductId == id)
            .ToListAsync();

        var target = images.FirstOrDefault(i => i.Id == imageId);
        if (target == null) return NotFound();

        foreach (var image in images)
            image.IsMain = image.Id == imageId;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Главное изображение изменено";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.AdminOrManager)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        var image = await _context.ProductImages
            .FirstOrDefaultAsync(i => i.Id == imageId && i.ProductId == id);

        if (image == null) return NotFound();

        _context.ProductImages.Remove(image);
        await _context.SaveChangesAsync();

        if (image.IsMain)
        {
            var next = await _context.ProductImages
                .Where(i => i.ProductId == id)
                .OrderBy(i => i.Id)
                .FirstOrDefaultAsync();

            if (next != null)
            {
                next.IsMain = true;
                await _context.SaveChangesAsync();
            }
        }

        TempData["Success"] = "Изображение удалено";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.AdminOrManager)]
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
    [Authorize(Roles = AppRoles.AdminOrManager)]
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

    private static List<ProductImageInfoViewModel> MapImages(IEnumerable<ProductImage> images) =>
        images
            .OrderByDescending(i => i.IsMain)
            .ThenBy(i => i.Id)
            .Select(i => new ProductImageInfoViewModel { Id = i.Id, IsMain = i.IsMain, MimeType = i.MimeType })
            .ToList();

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static async Task<(List<UploadedImage> Images, List<string> Errors)> ReadUploadedImagesAsync(
        List<IFormFile>? files)
    {
        var images = new List<UploadedImage>();
        var errors = new List<string>();

        if (files == null || files.Count == 0) return (images, errors);

        if (files.Count > MaxImagesPerUpload)
        {
            errors.Add($"Можно загрузить не более {MaxImagesPerUpload} изображений за раз");
            return (images, errors);
        }

        foreach (var file in files)
        {
            if (file.Length == 0) continue;

            if (file.Length > MaxImageSize)
            {
                errors.Add($"Файл «{file.FileName}» больше 5 МБ");
                continue;
            }

            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var data = stream.ToArray();
            var mimeType = DetectImageMimeType(data);

            if (mimeType == null)
            {
                errors.Add($"Файл «{file.FileName}» не является изображением JPEG, PNG, GIF или WebP");
                continue;
            }

            images.Add(new UploadedImage(data, mimeType));
        }

        return (images, errors);
    }

    private static string? DetectImageMimeType(byte[] data)
    {
        if (data.Length < 12) return null;

        if (data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
            return "image/jpeg";

        if (data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
            return "image/png";

        if (data[0] == 0x47 && data[1] == 0x49 && data[2] == 0x46)
            return "image/gif";

        if (data[0] == 0x52 && data[1] == 0x49 && data[2] == 0x46 && data[3] == 0x46 &&
            data[8] == 0x57 && data[9] == 0x45 && data[10] == 0x42 && data[11] == 0x50)
            return "image/webp";

        return null;
    }

    private sealed record UploadedImage(byte[] Data, string MimeType);
}
