using TechShop.Models;

namespace TechShop.ViewModels.Products;

/// <summary>
/// Модель страницы подробной информации о товаре.
/// </summary>
public class ProductDetailsViewModel
{
    /// <summary>
    /// Товар с категорией, брендом, поставщиком, изображениями и остатками на складах.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Изображения товара, отсортированные так, что главное изображение идёт первым.
    /// </summary>
    public List<ProductImage> Images { get; set; } = new();

    /// <summary>
    /// Отзывы о товаре, отсортированные по дате создания.
    /// </summary>
    public List<Review> Reviews { get; set; } = new();

    /// <summary>
    /// Средняя оценка товара; null, если отзывов нет.
    /// </summary>
    public double? AverageRating { get; set; }

    /// <summary>
    /// Количество отзывов о товаре.
    /// </summary>
    public int ReviewsCount { get; set; }

    /// <summary>
    /// Суммарное количество товара на всех складах.
    /// </summary>
    public int TotalStock { get; set; }

    /// <summary>
    /// Похожие товары из той же категории или того же бренда.
    /// </summary>
    public List<ProductCardViewModel> RelatedProducts { get; set; } = new();
}
