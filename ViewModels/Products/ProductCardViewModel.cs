namespace TechShop.ViewModels.Products;

/// <summary>
/// Краткие данные товара для отображения в карточке каталога.
/// </summary>
public class ProductCardViewModel
{
    /// <summary>
    /// Идентификатор товара.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Артикул товара (SKU).
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Название товара.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Краткое описание товара.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Цена товара в рублях.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Название категории товара.
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// Название бренда товара.
    /// </summary>
    public string BrandName { get; set; } = string.Empty;

    /// <summary>
    /// Название поставщика товара; null, если поставщик не указан.
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// Идентификатор главного изображения товара; null, если изображений нет.
    /// </summary>
    public int? MainImageId { get; set; }

    /// <summary>
    /// Средняя оценка товара; null, если отзывов нет.
    /// </summary>
    public double? AverageRating { get; set; }

    /// <summary>
    /// Количество отзывов на товар.
    /// </summary>
    public int ReviewsCount { get; set; }

    /// <summary>
    /// Суммарное количество товара на всех складах.
    /// </summary>
    public int TotalStock { get; set; }

    /// <summary>
    /// Дата и время добавления товара.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Признак наличия у товара изображения.
    /// </summary>
    public bool HasImage => MainImageId.HasValue;

    /// <summary>
    /// Признак наличия товара на складах.
    /// </summary>
    public bool InStock => TotalStock > 0;
}
