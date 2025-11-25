using System;
using System.Collections.Generic;

namespace Barcode.Infraestructure.Model;

public partial class Product
{
    public uint Id { get; set; }

    public byte MarketId { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public decimal? Price { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    public virtual Market Market { get; set; } = null!;

    public virtual ICollection<Sample> Samples { get; set; } = new List<Sample>();
}
