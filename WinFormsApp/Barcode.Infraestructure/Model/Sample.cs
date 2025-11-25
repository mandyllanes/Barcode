using System;
using System.Collections.Generic;

namespace Barcode.Infraestructure.Model;

public partial class Sample
{
    public ushort Id { get; set; }

    public uint ProductId { get; set; }

    public string Code { get; set; } = null!;

    public uint? Control { get; set; }

    public decimal? Weight { get; set; }

    public string? CodeComplete { get; set; }

    public virtual Product Product { get; set; } = null!;
}
