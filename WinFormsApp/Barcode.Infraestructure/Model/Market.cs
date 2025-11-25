using System;
using System.Collections.Generic;

namespace Barcode.Infraestructure.Model;

public partial class Market
{
    public byte Id { get; set; }

    public string Iso { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
