using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class TbProveedor
{
    public int IdProveedor { get; set; }

    public string? NomEmpresa { get; set; }

    public string? NomContacto { get; set; }

    public string? CargoContacto { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? Pais { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<TbCompra> TbCompras { get; set; } = new List<TbCompra>();

    public virtual ICollection<TbProductoProveedor> TbProductoProveedors { get; set; } = new List<TbProductoProveedor>();
}
