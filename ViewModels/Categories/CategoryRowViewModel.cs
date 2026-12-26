namespace TechShop.ViewModels.Categories;

/// <summary>
/// Строка таблицы категорий с данными об иерархии и количестве товаров.
/// </summary>
public class CategoryRowViewModel
{
    /// <summary>
    /// Идентификатор категории.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название категории.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор родительской категории; null для корневого раздела.
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// Название родительской категории; null для корневого раздела.
    /// </summary>
    public string? ParentName { get; set; }

    /// <summary>
    /// Полный путь категории от корневого раздела, разделённый стрелками.
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// Уровень вложенности категории, начиная с 0 для корневых разделов.
    /// </summary>
    public int Depth { get; set; }

    /// <summary>
    /// Количество товаров, непосредственно привязанных к категории.
    /// </summary>
    public int DirectProductCount { get; set; }

    /// <summary>
    /// Количество товаров в категории с учётом всех подкатегорий.
    /// </summary>
    public int TotalProductCount { get; set; }

    /// <summary>
    /// Количество непосредственно вложенных подкатегорий.
    /// </summary>
    public int ChildrenCount { get; set; }

    /// <summary>
    /// Признак наличия вложенных подкатегорий.
    /// </summary>
    public bool HasChildren => ChildrenCount > 0;

    /// <summary>
    /// Признак того, что категорию можно удалить: в ней нет товаров и подкатегорий.
    /// </summary>
    public bool CanDelete => DirectProductCount == 0 && ChildrenCount == 0;
}
