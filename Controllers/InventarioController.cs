using appQatunaSist.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace appQatunaSist.Controllers
{
  public class InventarioController : Controller
  {
    private readonly IConfiguration _config;
    private readonly AppDBContext _context;
    public InventarioController(IConfiguration config, AppDBContext context)
    {
      _config = config;
      _context = context;
    }

    // Método para listar productos con paginación y filtro
    public async Task<IActionResult> ListadoProductos(string filtro, int pagina = 1)
    {
      int productosPorPagina = 10;

      // Consulta base con Include
      var consulta = _context.Productos
          .Include(p => p.Categoria)
          .AsQueryable();

      // Aplicar filtro si existe
      if (!string.IsNullOrEmpty(filtro))
      {
        filtro = filtro.ToLower();
        consulta = consulta.Where(p =>
            (p.Nombre != null && p.Nombre.ToLower().Contains(filtro)) ||
            (p.Descripcion != null && p.Descripcion.ToLower().Contains(filtro)) ||
            (p.Categoria != null && p.Categoria.Nombre.ToLower().Contains(filtro))
        );
      }

      // Paginación
      int totalProductos = await consulta.CountAsync();
      int totalPaginas = (int)Math.Ceiling((double)totalProductos / productosPorPagina);

      var productosPaginados = await consulta
          .Skip((pagina - 1) * productosPorPagina)
          .Take(productosPorPagina)
          .ToListAsync();

      // Pasar datos a la vista
      ViewBag.PaginaActual = pagina;
      ViewBag.TotalPaginas = totalPaginas;
      ViewBag.Filtro = filtro;

      return View(productosPaginados);
    }

    // Método para crear o actualizar un producto
    private async Task<(string mensaje, int idGenerado)> MergeProducto(Producto reg)
    {
      string mensaje = "";
      int idGenerado = 0;

      try
      {
        if (reg.IdProducto == 0)
        {
          // Insertar nuevo producto
          _context.Productos.Add(reg);
        }
        else
        {
          // Actualizar producto existente
          _context.Productos.Update(reg);
        }

        await _context.SaveChangesAsync();
        idGenerado = reg.IdProducto;
        mensaje = $"Producto guardado exitosamente con ID: {idGenerado}";
      }
      catch (DbUpdateException ex)
      {
        mensaje = "Error en la base de datos: " + ex.Message;
      }
      catch (Exception ex)
      {
        mensaje = "Error general: " + ex.Message;
      }

      return (mensaje, idGenerado);
    }

    // Vista para crear un producto
    public async Task<IActionResult> CrearProducto()
    {
      ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "IdCategoria", "Nombre");
      return View();
    }

    // Acción para manejar el POST de creación/actualización de productos
    [HttpPost]
    public async Task<IActionResult> CrearProducto(Producto reg)
    {
      if (!ModelState.IsValid)
      {
        ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "IdCategoria", "Nombre", reg.IdCategoria);
        return View(reg);
      }

      _context.Productos.Add(reg);
      await _context.SaveChangesAsync();

      TempData["Mensaje"] = "Producto creado exitosamente.";
      return RedirectToAction(nameof(ListadoProductos));
    }

    // Vista para detalles del producto
    public async Task<IActionResult> Detalles(int id)
    {
      var producto = await _context.Productos
          .Include(p => p.Categoria)
          .FirstOrDefaultAsync(p => p.IdProducto == id);

      if (producto == null)
      {
        return NotFound();
      }

      return View(producto);
    }

    // Vista para editar un producto
    public async Task<IActionResult> Editar(int id)
    {
      var producto = await _context.Productos
          .Include(p => p.Categoria)
          .FirstOrDefaultAsync(p => p.IdProducto == id);

      if (producto == null)
      {
        return NotFound();
      }

      ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "IdCategoria", "Nombre");
      return View(producto);
    }

    // Acción POST para editar un producto
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Producto reg)
    {
      if (ModelState.IsValid)
      {
        _context.Update(reg);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = "Producto actualizado exitosamente.";
        return RedirectToAction(nameof(ListadoProductos));
      }

      ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "IdCategoria", "Nombre", reg.IdCategoria);
      return View(reg);
    }

    // Acción para eliminar un producto
    public async Task<IActionResult> Eliminar(int id)
    {
      var producto = await _context.Productos.FindAsync(id);
      if (producto == null)
      {
        return NotFound();
      }

      _context.Productos.Remove(producto);
      await _context.SaveChangesAsync();
      TempData["Mensaje"] = "Producto eliminado exitosamente.";

      return RedirectToAction(nameof(ListadoProductos));
    }
  }
}
