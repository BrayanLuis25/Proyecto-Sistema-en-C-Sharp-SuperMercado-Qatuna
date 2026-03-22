using appQatunaSist.Models;
using appQatunaSist.Service;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

//✅ ¿Dónde se instancia IConfiguration? 	Objeto IConfiguration generado automáticamente
var builder = WebApplication.CreateBuilder(args);
// Agregar los servicios al contenedor.
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sql")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
     
      options.Cookie.HttpOnly = true;
      options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Usar cookies solo en HTTPS
      options.SlidingExpiration = true; // Hacer que la sesión caduque después de un periodo de inactividad
      options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Establecer el tiempo de expiración de la sesión
    options.LoginPath = "/Acceso/Login"; // Redirigir a la página de login si no está autenticado
      options.AccessDeniedPath = "/Acceso/AccesoDenegado";
    });
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Acceso}/{action=Login}/{id?}");

app.Run();
