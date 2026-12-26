namespace TechShop.ViewModels.Categories;

/// <summary>
/// Модель страницы списка категорий: дерево категорий, результаты поиска и сводные показатели.
/// </summary>
public class CategoryIndexViewModel
{
    /// <summary>
    /// Категории для отображения в таблице (дерево или результаты поиска).
    /// </summary>
    public List<CategoryRowViewModel> Categories { get; set; } = new();

    /// <summary>
    /// Поисковый запрос по названию категории.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Общее количество категорий в базе данных.
    /// </summary>
    public int TotalCategories { get; set; }

    /// <summary>
    /// Количество корневых разделов верхнего уровня.
    /// </summary>
    public int RootCategories { get; set; }

    /// <summary>
    /// Количество подкатегорий всех уровней вложенности.
    /// </summary>
    public int Subcategories { get; set; }

    /// <summary>
    /// Общее количество товаров в каталоге.
    /// </summary>
    public int TotalProducts { get; set; }

    /// <summary>
    /// Признак того, что выполнена фильтрация по поисковому запросу.
    /// </summary>
    public bool HasSearch => !string.IsNullOrWhiteSpace(Search);
}
