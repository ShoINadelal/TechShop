namespace TechShop.ViewModels.Products;

/// <summary>
/// Краткая информация о сохранённом изображении товара для формы редактирования.
/// </summary>
public class ProductImageInfoViewModel
{
    /// <summary>
    /// Идентификатор изображения.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Признак того, что изображение является главным.
    /// </summary>
    public bool IsMain { get; set; }

    /// <summary>
    /// MIME-тип изображения, например image/png.
    /// </summary>
    public string MimeType { get; set; } = string.Empty;
}
