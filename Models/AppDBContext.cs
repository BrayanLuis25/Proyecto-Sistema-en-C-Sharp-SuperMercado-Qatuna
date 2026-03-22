using System;
using System.Collections.Generic;
using appQatunaSist.Models;
using Humanizer.Configuration;
using Microsoft.EntityFrameworkCore;

namespace appQatunaSist.Models;

//Tu clase AppDBContext hereda de DbContext, lo que significa que representa una base de datos completa y contiene la configuración y acceso a las tablas.
public partial class AppDBContext : DbContext
{
    /*Correcto. En el código que has mostrado, la variable _configuration recibe el objeto IConfiguration a través de la inyección de dependencias, y puedes utilizarla en cualquier 
	   * parte de la clase AppDBContext para acceder a la configuración.*/
	  private readonly IConfiguration _configuration;

  // DbContextOptions<AppDBContext>: Indica cómo configurar tu contexto(por ejemplo, qué cadena de conexión usar, qué proveedor de base de datos, etc.).
  public AppDBContext(DbContextOptions<AppDBContext> options, IConfiguration configuration) //Inyectas la configuración desde appsettings.json u otras fuentes (cadena de conexión, por ejemplo).
      : base(options) //Llamas al constructor  :base(options) de DbContext, pasando esas opciones.
  {
		    _configuration = configuration;

        
	    }


public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TbCompra> TbCompras { get; set; }

    public virtual DbSet<TbDetalleCompra> TbDetalleCompras { get; set; }

    public virtual DbSet<TbProductoProveedor> TbProductoProveedors { get; set; }

    public virtual DbSet<TbProveedor> TbProveedors { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    if (!optionsBuilder.IsConfigured)	    {
	      var connectionString = _configuration.GetConnectionString("sql");
	      optionsBuilder.UseSqlServer(connectionString);
	    }
	  }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__02AA0785C77DD98C");

            entity.Property(e => e.IdCategoria).HasColumnName("ID_Categoria");
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(50);
          // Relación con Productos: Una categoría puede tener muchos productos
          entity.HasMany(c => c.Productos)  // Una categoría tiene muchos productos
          .WithOne(p => p.Categoria)  // Cada producto tiene una categoría
          .HasForeignKey(p => p.IdCategoria)  // La clave foránea está en Producto
          .OnDelete(DeleteBehavior.ClientSetNull)  // Si se elimina una categoría, no se eliminan los productos
          .HasConstraintName("FK_Productos_Categorias");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__9B4120E2D54AD71A");

            entity.Property(e => e.IdProducto).HasColumnName("ID_Producto");
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.FechaVencimiento).HasColumnName("Fecha_Vencimiento");
            entity.Property(e => e.IdCategoria).HasColumnName("ID_Categoria");
          
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Categoria)//3. Relación de clave foránea entre Producto y Categoria:
            .WithMany(p => p.Productos) // Una Categoria puede tener muchos Productos
                .HasForeignKey(d => d.IdCategoria)// Clave foránea
                .OnDelete(DeleteBehavior.ClientSetNull) // Si se elimina una categoría, no se eliminan los productos
                .HasConstraintName("FK_Productos_Categorias");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Roles__2A49584CCF91217D");

            entity.HasIndex(e => e.NombreRol, "UQ__Roles__4F0B537FA87EDF5D").IsUnique();

            entity.Property(e => e.DescripcionRol)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NombreRol)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbCompra>(entity =>
        {
            entity.HasKey(e => e.IdCompra).HasName("PK__tb_compr__A9D5994EE82A929F");

            entity.ToTable("tb_compra");

            entity.Property(e => e.IdCompra)
                .ValueGeneratedNever()
                .HasColumnName("ID_Compra");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IdCajero).HasColumnName("ID_Cajero");
            entity.Property(e => e.IdProveedor).HasColumnName("ID_Proveedor");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.TbCompras)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK__tb_compra__ID_Pr__5812160E");
        });

        modelBuilder.Entity<TbDetalleCompra>(entity =>
        {
            entity.HasKey(e => new { e.IdCompra, e.IdProducto }).HasName("PK__tb_detal__90618B40E24D9F75");

            entity.ToTable("tb_detalleCompra");

            entity.Property(e => e.IdCompra).HasColumnName("ID_Compra");
            entity.Property(e => e.IdProducto).HasColumnName("ID_Producto");
            entity.Property(e => e.PrecioUnitarioC).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.TbDetalleCompras)
                .HasForeignKey(d => d.IdCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tb_detall__ID_Co__5AEE82B9");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbDetalleCompras)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tb_detall__ID_Pr__5BE2A6F2");
        });

        modelBuilder.Entity<TbProductoProveedor>(entity =>
        {
            entity.HasKey(e => new { e.IdProducto, e.IdProveedor }).HasName("PK__tb_produ__7C9772909E1016E9");

            entity.ToTable("tb_productoProveedor");

            entity.Property(e => e.IdProducto).HasColumnName("ID_Producto");
            entity.Property(e => e.IdProveedor).HasColumnName("ID_Proveedor");
            entity.Property(e => e.PrecioCompra).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbProductoProveedors)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tb_produc__ID_Pr__5441852A");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.TbProductoProveedors)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tb_produc__ID_Pr__5535A963");
        });

        modelBuilder.Entity<TbProveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PK__tb_prove__7D65272FB9CFFFAC");

            entity.ToTable("tb_proveedor");

            entity.Property(e => e.IdProveedor)
                .ValueGeneratedNever()
                .HasColumnName("ID_Proveedor");
            entity.Property(e => e.CargoContacto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("cargoContacto");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.NomContacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nomContacto");
            entity.Property(e => e.NomEmpresa)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nomEmpresa");
            entity.Property(e => e.Pais)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("pais");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuarios__5B65BF972CB484E6");

            entity.HasIndex(e => e.NombreUsuario, "UQ__Usuarios__6B0F5AE056EA7120").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Usuarios__A9D1053425B76CAB").IsUnique();

            entity.Property(e => e.ContraseñaHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EstadoUsuario).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaEliminacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasMany(d => d.IdRols).WithMany(p => p.IdUsuarios)
                .UsingEntity<Dictionary<string, object>>(
                    "UsuariosRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("IdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UsuariosR__IdRol__412EB0B6"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UsuariosR__IdUsu__403A8C7D"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdRol").HasName("PK__Usuarios__89C12A13658858EF");
                        j.ToTable("UsuariosRoles");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
