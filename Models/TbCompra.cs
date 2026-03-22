using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class TbCompra
{
    public int IdCompra { get; set; }

    public DateOnly? FechaCompra { get; set; }

    public TimeOnly? HoraCompra { get; set; }

    public int? IdCajero { get; set; }

    public int? IdProveedor { get; set; }

    public string? Estado { get; set; }

    public virtual TbProveedor? IdProveedorNavigation { get; set; }

    public virtual ICollection<TbDetalleCompra> TbDetalleCompras { get; set; } = new List<TbDetalleCompra>();
}
