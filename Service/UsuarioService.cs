
using appQatunaSist.DTO;
using appQatunaSist.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace appQatunaSist.Service
{   public interface IUsuarioService
  /*El principio de inversión de dependencias establece qu
   las clases deben depender de abstracciones (interfaces)
    y no de implementaciones concretas. Esto tiene varios beneficios importantes:

*/
  {

    Task<Usuario> RegistrarUsuarioAsync(UsuarioVM usuario);
    Task<bool> VerificarUsuarioAsync(string login, string contrasena);
    Task IniciarSesionAsync(Usuario usuario, HttpContext httpContext);
    Task<Usuario?> ObtenerUsuarioPorLoginAsync(string login);
  }
  public class UsuarioService : IUsuarioService
  {
    private readonly AppDBContext _appDBContext;

    public UsuarioService(AppDBContext appDBContext)
    {
      _appDBContext = appDBContext;
    }
//entidad usuario -persona usuario en java algo concreto o isntancaia usuario
    public async Task<Usuario> RegistrarUsuarioAsync(UsuarioVM usuarioVM)
    {
      var passwordHasher = new PasswordHasher<Usuario>();

      var nuevoUsuario = new Usuario
      {
        NombreUsuario = usuarioVM.Loginu,
        Email = usuarioVM.Email,
        FechaCreacion = DateTime.UtcNow,
        EstadoUsuario = true
      };

      nuevoUsuario.ContraseñaHash = passwordHasher.HashPassword(nuevoUsuario, usuarioVM.Contraseña);

      _appDBContext.Usuarios.Add(nuevoUsuario);
      await _appDBContext.SaveChangesAsync();

      return nuevoUsuario;
    }

    public async Task<bool> VerificarUsuarioAsync(string login, string contraseña)
    {
      var usuario = await _appDBContext.Usuarios
          .FirstOrDefaultAsync(u => u.NombreUsuario == login || u.Email == login);

      if (usuario == null) return false;// Si no existe el usuario, retorna false
                                        // Debug: Verificar los valores
      Console.WriteLine("Login recibido: " + login);
      Console.WriteLine("Usuario encontrado: " + usuario?.NombreUsuario);


      var passwordHasher = new PasswordHasher<Usuario>();
      // Verificar si la contraseña coincide con el hash almacenado en la base de datos
      var resultado = passwordHasher.VerifyHashedPassword( usuario, usuario.ContraseñaHash, contraseña.Trim());

      // Debug: Mostrar resultado de la verificación
      Console.WriteLine($"Resultado de la verificación: {resultado}");

      return resultado == PasswordVerificationResult.Success;
    }
    /**********************************+-----OOBTENERR--------------****************************************************/

    public async Task<Usuario?> ObtenerUsuarioPorLoginAsync(string login)
    {
      return await _appDBContext.Usuarios
          .FirstOrDefaultAsync(u => u.NombreUsuario == login || u.Email == login);
    }

    public async Task IniciarSesionAsync(Usuario usuario, HttpContext httpContext)
    {
      var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario)
        };

      var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
      var principal = new ClaimsPrincipal(identity);

      await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }
  }

}
