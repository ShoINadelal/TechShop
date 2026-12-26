using TechShop.ViewModels.Shared;

namespace TechShop.ViewModels.Categories;

/// <summary>
/// Вариант категории для фильтра каталога товаров с учётом иерархии и количества товаров.
/// </summary>
public class CategoryFilterOption : LookupOption
{
    /// <summary>
    /// Идентификатор родительской категории; null для корневого раздела.
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// Уровень вложенности категории, начиная с 0 для корневых разделов.
    /// </summary>
    public int Depth { get; set; }

    /// <summary>
    /// Количество товаров в категории с учётом всех подкатегорий.
    /// </summary>
    public int ProductCount { get; set; }
}
