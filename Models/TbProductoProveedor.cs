using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class TbProductoProveedor
{
    public int IdProducto { get; set; }

    public int IdProveedor { get; set; }

    public decimal? PrecioCompra { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual TbProveedor IdProveedorNavigation { get; set; } = null!;
}
