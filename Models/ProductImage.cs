using System;
using System.Collections.Generic;

namespace TechShop.Models;

public partial class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public byte[] ImageData { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public bool IsMain { get; set; }

    public virtual Product Product { get; set; } = null!;
}
