using TechShop.ViewModels.Categories;
using TechShop.ViewModels.Shared;

namespace TechShop.ViewModels.Products;

/// <summary>
/// Модель страницы каталога товаров: список товаров, активные фильтры, пагинация и справочники.
/// </summary>
public class ProductIndexViewModel
{
    /// <summary>
    /// Товары, отображаемые на текущей странице каталога.
    /// </summary>
    public List<ProductCardViewModel> Products { get; set; } = new();

    /// <summary>
    /// Поисковый запрос по названию, бренду или артикулу товара.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Идентификатор выбранной категории.
    /// </summary>
    public int? CategoryId { get; set; }

    /// <summary>
    /// Идентификатор выбранного бренда.
    /// </summary>
    public int? BrandId { get; set; }

    /// <summary>
    /// Идентификатор выбранного поставщика.
    /// </summary>
    public int? SupplierId { get; set; }

    /// <summary>
    /// Минимальная цена отфильтрованных товаров.
    /// </summary>
    public decimal? MinPrice { get; set; }

    /// <summary>
    /// Максимальная цена отфильтрованных товаров.
    /// </summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// Фильтр по наличию: true — только в наличии, false — только отсутствующие, null — все товары.
    /// </summary>
    public bool? InStock { get; set; }

    /// <summary>
    /// Код выбранной сортировки.
    /// </summary>
    public string Sort { get; set; } = "name";

    /// <summary>
    /// Номер текущей страницы.
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Количество товаров на странице.
    /// </summary>
    public int PageSize { get; set; } = 12;

    /// <summary>
    /// Общее количество товаров, подходящих под условия фильтрации.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Список категорий для фильтра с учётом иерархии и количества товаров.
    /// </summary>
    public List<CategoryFilterOption> Categories { get; set; } = new();

    /// <summary>
    /// Список брендов для фильтра.
    /// </summary>
    public List<LookupOption> Brands { get; set; } = new();

    /// <summary>
    /// Список поставщиков для фильтра.
    /// </summary>
    public List<LookupOption> Suppliers { get; set; } = new();

    /// <summary>
    /// Общее количество страниц каталога.
    /// </summary>
    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    /// <summary>
    /// Порядковый номер первого товара на текущей странице.
    /// </summary>
    public int PageFrom => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;

    /// <summary>
    /// Порядковый номер последнего товара на текущей странице.
    /// </summary>
    public int PageTo => Math.Min(Page * PageSize, TotalCount);

    /// <summary>
    /// Признак того, что задан хотя бы один фильтр.
    /// </summary>
    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        CategoryId.HasValue ||
        BrandId.HasValue ||
        SupplierId.HasValue ||
        MinPrice.HasValue ||
        MaxPrice.HasValue ||
        InStock.HasValue;
}
