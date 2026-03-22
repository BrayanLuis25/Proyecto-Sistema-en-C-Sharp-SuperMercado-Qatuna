using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public int IdCategoria { get; set; }// Solo necesitamos esta propiedad para la categoría //LACLAVEFPRANEA
                                        // Relación con la categoría
  public virtual Categoria Categoria { get; set; } // Esto debería existir para la relación de clave foránea


    public virtual ICollection<TbDetalleCompra> TbDetalleCompras { get; set; } = new List<TbDetalleCompra>();

    public virtual ICollection<TbProductoProveedor> TbProductoProveedors { get; set; } = new List<TbProductoProveedor>();
}
