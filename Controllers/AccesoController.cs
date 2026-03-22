using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using appQatunaSist.DTO;

using appQatunaSist.Models;

using appQatunaSist.Service;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace appQatunaSist.Controllers
{
  [Authorize]
  public class AccesoController : Controller
  {
    private readonly IUsuarioService _usuarioService;
    

    public AccesoController(IUsuarioService usuarioService)
    {
      _usuarioService = usuarioService;
    }
 

      [HttpGet, AllowAnonymous]
      public IActionResult Registrar()
      {
        return View();
      }

      [HttpPost]
      [ValidateAntiForgeryToken, AllowAnonymous]
      public async Task<IActionResult>Registrar(UsuarioVM usuario)
      {
        if (ModelState.IsValid)
        {
          try
          {
            var nuevoUsuario = await _usuarioService.RegistrarUsuarioAsync(usuario);
            return RedirectToAction("Login", "Acceso");
          }
          catch (Exception ex)
          {
            ModelState.AddModelError(string.Empty, ex.Message);
          }
        }

        return View("Registrar", usuario);
      }

      [HttpGet, AllowAnonymous]
      public IActionResult Login()
      {
        return View();
      }
/*2️⃣ Model Binding en acción
En el controlador:
[HttpPost]
public async Task<IActionResult> Login(LoginVM usuario)
ASP.NET Core hace automáticamente:
Crea una instancia del modelo:
var usuario = new LoginVM();*/
      [HttpPost, AllowAnonymous]
      [ValidateAntiForgeryToken]
      public async Task<IActionResult>Login(LoginVM usuario)
      {
        if (ModelState.IsValid)
        {
          try
          {
            bool usuarioValido = await _usuarioService.VerificarUsuarioAsync(usuario.Loginn, usuario.Contraseña);

            if (usuarioValido)
            {
              var usuarioExistente = await _usuarioService.ObtenerUsuarioPorLoginAsync(usuario.Loginn);

              if (usuarioExistente != null)
              {
                await _usuarioService.IniciarSesionAsync(usuarioExistente, HttpContext);
              //Agregar el nombre del usuario a ViewBag para pasarlo a la vista
                            ViewBag.UsuarioNombre = usuarioExistente.NombreUsuario;
              return RedirectToAction("Index", "Home");
              }
            }

            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
          }
          catch (Exception ex)
          {
            ModelState.AddModelError(string.Empty, $"Error al iniciar sesión: {ex.Message}");
          }
        }
        // Si algo falla, vuelve a la vista de login
        return View("Login", usuario);
      }

      public async Task<IActionResult>
          Salir()
      {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Acceso");
      }
    }
  }




