using System;
using System.Collections.Generic;

namespace appQatunaSist.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string ContraseñaHash { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public DateTime? FechaEliminacion { get; set; }

    public bool EstadoUsuario { get; set; }

    public virtual ICollection<Role> IdRols { get; set; } = new List<Role>();
}
