using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!; //Es un string que contiene el nombre de la categoría. La asignación = null!; asegura que el valor no será nulo (por lo tanto, es obligatorio).

  public string? Descripcion { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
