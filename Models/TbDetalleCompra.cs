using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class TbDetalleCompra
{
    public int IdCompra { get; set; }

    public int IdProducto { get; set; }

    public int? CantidadC { get; set; }

    public decimal? PrecioUnitarioC { get; set; }

    public virtual TbCompra IdCompraNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
