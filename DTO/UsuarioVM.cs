using System.ComponentModel.DataAnnotations;

namespace appQatunaSist.DTO
{
  public class UsuarioVM
  {
   
      [Required]
      [Display(Name = "Nombre de usuario")]
      public string ?Loginu { get; set; }

      [Required]
      [EmailAddress]
      [Display(Name = "Correo electrónico")]
      public string ? Email { get; set; }

      [Required]
      [DataType(DataType.Password)]
      [Display(Name = "Contraseña")]
      public string ?Contraseña{ get; set; }

      [Required]
      [DataType(DataType.Password)]
      [Compare("Contraseña", ErrorMessage = "Las contraseñas no coinciden.")]
      [Display(Name = "Confirmar contraseña")]
      public string ? ConfirmarContraseña{ get; set; }
      /*
      [Required(ErrorMessage = "Ingrese su nombre de usuario o correo electrónico")]
      public string Login { get; set; }= string.Empty;

      [Required(ErrorMessage = "Ingrese su contraseña")]
      [DataType(DataType.Password)]
      public string  ContraseñaHash { get; set; } = string.Empty;

      [Required(ErrorMessage = "Ingrese su correo electrónico")]
      [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
      public string  Email { get; set; } = string.Empty;

      [Required(ErrorMessage = "Confirme su contraseña")]
      [Compare("ContraseñaHash", ErrorMessage = "Las contraseñas no coinciden.")]
      public string ConfirmarContraseñaHash { get; set; } = string.Empty;
      /* o usa en vez de  ?= string.Empty;
      */
    }
}
