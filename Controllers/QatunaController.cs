using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace appQatunaSist.Controllers
{
  /*
  public class QatunaController : Controller
  {
    private readonly IConfiguration _config;
    public QatunaController(IConfiguration config)
    {
      _config = config;
    }
    IEnumerable<Producto> ListaProductos()
    {
      List<Producto> productos = new List<Producto>();
      using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:sql"]))
      {
        cn.Open();
        SqlCommand cmd = new SqlCommand("exec consulta_productos", cn);
        SqlDataReader dr = cmd.ExecuteReader();
        while (dr.Read())
        {

          productos.Add(new Producto()
          {
            idpro = dr.GetInt32(0),
            nombre = dr.GetString(1),
            descripcion = dr.GetString(2),
            precio = dr.GetDecimal(3),
            stock = dr.GetInt32(4),
            fecvec = dr.GetDateTime(5),
            NombreCategoria = dr.GetString(6)


          });
        }
        dr.Close();
      }
      return productos;
    }
    public async Task<IActionResult> Listado_Productos(string filtro, int pagina = 1)
    {
      int productosPorPagina = 10;
      var listaCompleta = ListaProductos();


      if (!string.IsNullOrEmpty(filtro))
      {
        listaCompleta = listaCompleta.Where(p =>
            (p.nombre?.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (p.descripcion?.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (p.NombreCategoria?.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false)
        ).ToList();
      }

      int totalProductos = listaCompleta.Count();
      int totalPaginas = (int)Math.Ceiling((double)totalProductos / productosPorPagina);


      var productosPaginados = listaCompleta
          .Skip((pagina - 1) * productosPorPagina)
          .Take(productosPorPagina);


      ViewBag.PaginaActual = pagina;
      ViewBag.TotalPaginas = totalPaginas;
      ViewBag.Filtro = filtro;

      return View(productosPaginados);
    }






    string mergeProducto(Producto reg, out int idGenerado)
    {
      string mensaje = "";
      idGenerado = 0;
      using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:sql"]))
      {
        try
        {
          SqlCommand cmd = new SqlCommand("CrearProducto", cn);
          cmd.CommandType = CommandType.StoredProcedure;

          cmd.Parameters.AddWithValue("@Nombre", reg.nombre);
          cmd.Parameters.AddWithValue("@Descripcion", reg.descripcion);
          cmd.Parameters.AddWithValue("@Precio", reg.precio);
          cmd.Parameters.AddWithValue("@Stock", reg.stock);
          cmd.Parameters.AddWithValue("@Fecha_Vencimiento", reg.fecvec);
          cmd.Parameters.AddWithValue("@ID_Categoria", reg.ID_Categoria);

          cn.Open();
          idGenerado = Convert.ToInt32(cmd.ExecuteScalar()); // Capturar el ID generado
          mensaje = $"Producto creado exitosamente con ID: {idGenerado}";
        }
        catch (SqlException ex)
        {
          mensaje = "Error en la base de datos: " + ex.Message;
        }
        catch (Exception ex)
        {
          mensaje = "Error general: " + ex.Message;
        }
        finally
        {
          cn.Close();
        }
      }
      return mensaje;
    }


    public async Task<IActionResult> CrearProduct()
    {
      ViewBag.Categorias = await Task.Run(() => ListaCategorias());
      return View();
    }

    [HttpPost]
    public async Task<IActionResult> CrearProduct(Producto reg)
    {
      ModelState.Remove("NombreCategoria");

      if (!ModelState.IsValid)
      {
        ViewBag.Categorias = await Task.Run(() => ListaCategorias());
        return View(reg);
      }


      int idGenerado;
      ViewBag.mensaje = mergeProducto(reg, out idGenerado);


      TempData["Mensaje"] = $"Producto creado exitosamente con ID: {idGenerado}";

      return RedirectToAction("Listado_Productos");
    }



    IEnumerable<Categoria> ListaCategorias()
    {
      List<Categoria> categorias = new List<Categoria>();
      using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:sql"]))
      {
        cn.Open();
        SqlCommand cmd = new SqlCommand("SELECT ID_Categoria, Nombre FROM Categorias", cn);
        SqlDataReader dr = cmd.ExecuteReader();
        while (dr.Read())
        {
          categorias.Add(new Categoria()
          {
            ID_Categoria = dr.GetInt32(0),
            Nombre = dr.GetString(1)
          });
        }
        dr.Close();
      }
      return categorias;
    }


    public async Task<IActionResult> Detalles(int id)
    {
      Producto producto = await Task.Run(() => ObtenerProductoPorId(id));
      if (producto == null)
      {
        return NotFound();
      }

      return View(producto);
    }

    Producto ObtenerProductoPorId(int id)
    {
      Producto producto = null;
      using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:sql"]))
      {
        cn.Open();
        SqlCommand cmd = new SqlCommand("ObtenerProductoPorId", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@ID_Producto", id);

        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
          producto = new Producto()
          {
            idpro = dr.GetInt32(0),
            nombre = dr.GetString(1),
            descripcion = dr.GetString(2),
            precio = dr.GetDecimal(3),
            stock = dr.GetInt32(4),
            fecvec = dr.IsDBNull(5) ? (DateTime?)null : dr.GetDateTime(5),
            ID_Categoria = dr.GetInt32(6),
            NombreCategoria = dr.GetString(7)
          };
        }
        dr.Close();
      }
      return producto;
    }



    public async Task<IActionResult> Editar(int id)
    {
      Producto producto = await Task.Run(() => ObtenerProductoPorId(id));
      if (producto == null)
      {
        return NotFound();
      }
      Console.WriteLine($"Producto cargado - ID_Categoria: {producto.ID_Categoria}");
      ViewBag.Categorias = await Task.Run(() => ListaCategorias());

      return View(producto);
    }


    [HttpPost]

    public async Task<IActionResult> Editar(Producto reg)
    {
      using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:sql"]))
      {
        cn.Open();
        SqlCommand cmd = new SqlCommand("EXEC EditarProducto @ID_Producto, @Nombre, @Descripcion, @Precio, @Stock, @Fecha_Vencimiento, @ID_Categoria", cn);

        cmd.Parameters.AddWithValue("@ID_Producto", reg.idpro);
        cmd.Parameters.AddWithValue("@Nombre", reg.nombre);
        cmd.Parameters.AddWithValue("@Descripcion", reg.descripcion);
        cmd.Parameters.AddWithValue("@Precio", reg.precio);
        cmd.Parameters.AddWithValue("@Stock", reg.stock);
        cmd.Parameters.AddWithValue("@Fecha_Vencimiento", reg.fecvec);
        cmd.Parameters.AddWithValue("@ID_Categoria", reg.ID_Categoria);

        cmd.ExecuteNonQuery();

      }

      return RedirectToAction("Listado_Productos");
    }

    public IActionResult Index()
    {
      return View();

    }

    public async Task<IActionResult> Eliminar(int id)
    {
      string mensaje = await Task.Run(() => EliminarProductoDeBaseDatos(id));
      TempData["Mensaje"] = mensaje;
      return RedirectToAction("Listado_Productos");
    }

    private string EliminarProductoDeBaseDatos(int id)
    {
      string mensaje = "";
      using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:sql"]))
      {
        try
        {
          cn.Open();
          // Eliminar el producto
          SqlCommand cmd = new SqlCommand("EXEC EliminarProducto @ID_Producto", cn);
          cmd.Parameters.AddWithValue("@ID_Producto", id);
          cmd.ExecuteNonQuery();

          // Reseed el contador
          SqlCommand reseedCmd = new SqlCommand("DBCC CHECKIDENT ('Productos', RESEED)", cn);
          reseedCmd.ExecuteNonQuery();

          mensaje = $"Producto con ID {id} eliminado exitosamente.";
        }
        catch (SqlException ex)
        {
          mensaje = $"Error en la base de datos: {ex.Message}";
        }
        catch (Exception ex)
        {
          mensaje = $"Error general: {ex.Message}";
        }
        finally
        {
          cn.Close();
        }
      }
      return mensaje;
    }

public IActionResult Index()
    {
      return View();
    }
  
  }
  */
}
