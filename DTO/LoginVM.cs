using System.ComponentModel.DataAnnotations;

namespace appQatunaSist.DTO
  //Analogía:Piensa en un namespace como una dirección postal. Así el sistema sabe de dónde viene la clase y cómo ubicarla.
{
  public class LoginVM
  {

    [Required]
    [Display(Name = "Nombre de usuario o correo")]
    public string? Loginn { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string? Contraseña { get; set; }

    
    // Campos para registro (opcionales para login)
    [EmailAddress]
    [Display(Name = "Correo electrónico")]
    public string? Email { get; set; }
    /*
    [DataType(DataType.Password)]
    [Compare("ContraseñaHash", ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string? ConfirmarContraseñaHash { get; set; }*/





    /*
    public string NombreUsuario { get; set; } = string.Empty;
    public string ContraseñaHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    */
  }
}
