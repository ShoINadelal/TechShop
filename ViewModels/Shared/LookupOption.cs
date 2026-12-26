namespace TechShop.ViewModels.Shared;

/// <summary>
/// Универсальный вариант выбора для выпадающих списков и фильтров.
/// </summary>
public class LookupOption
{
    /// <summary>
    /// Идентификатор варианта.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Отображаемое название варианта.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
