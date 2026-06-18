using System;
using System.Collections.Generic;
using LumitecAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LumitecAPI.Data;

public partial class LumitecContext : DbContext
{
    public LumitecContext()
    {
    }

    public LumitecContext(DbContextOptions<LumitecContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Abono> Abonos { get; set; }

    public virtual DbSet<ConsuElectricista> ConsuElectricistas { get; set; }

    public virtual DbSet<Consumidore> Consumidores { get; set; }

    public virtual DbSet<DetailSalesClient> DetailSalesClients { get; set; }

    public virtual DbSet<DetalleListaNegra> DetalleListaNegras { get; set; }

    public virtual DbSet<EstadoProducto> EstadoProductos { get; set; }

    public virtual DbSet<EstadosDeudore> EstadosDeudores { get; set; }

    public virtual DbSet<ListaNegra> ListaNegras { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SalesClientResume> SalesClientResumes { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("workstation id=Lumitec.mssql.somee.com;packet size=4096;user id=Lumitec_SQLLogin_1;pwd=uzaz6jxprp;data source=Lumitec.mssql.somee.com;persist security info=False;initial catalog=Lumitec;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Abono>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Abonos__3213E83F39FFC12A");

            entity.Property(e => e.Abono_deuda)
                .HasColumnType("money")
                .HasColumnName("Abono deuda");
            entity.Property(e => e.Factura_Deuda).HasColumnName("Factura Deuda");
            entity.Property(e => e.Fecha_Abono)
                .HasColumnType("datetime")
                .HasColumnName("Fecha Abono");
            entity.Property(e => e.ID_Usuario).HasColumnName("ID Usuario");

            entity.HasOne(d => d.Factura_DeudaNavigation).WithMany(p => p.Abonos)
                .HasForeignKey(d => d.Factura_Deuda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_deudas");

            entity.HasOne(d => d.ID_UsuarioNavigation).WithMany(p => p.Abonos)
                .HasForeignKey(d => d.ID_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Abono");
        });

        modelBuilder.Entity<ConsuElectricista>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__ConsuEle__3213E83F9DEDC9A0");

            entity.Property(e => e.Descripcion).HasMaxLength(17);
        });

        modelBuilder.Entity<Consumidore>(entity =>
        {
            entity.HasKey(e => e.IdConsumidor).HasName("PK__Consumid__9F510D9639E38DAB");

            entity.Property(e => e.Id_Role).HasColumnName("Id Role");
            entity.Property(e => e.NombreConsumidor).HasMaxLength(45);

            entity.HasOne(d => d.Id_RoleNavigation).WithMany(p => p.Consumidores)
                .HasForeignKey(d => d.Id_Role)
                .HasConstraintName("FK_RoleConsum");
        });

        modelBuilder.Entity<DetailSalesClient>(entity =>
        {
            entity.HasKey(e => e.ID_Sale).HasName("PK__DetailSa__2071DEA3043F5B76");

            entity.ToTable("DetailSalesClient");

            entity.Property(e => e.Price).HasColumnType("money");

            entity.HasOne(d => d.ID_ProductNavigation).WithMany(p => p.DetailSalesClients)
                .HasForeignKey(d => d.ID_Product)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetailSales_Products");

            entity.HasOne(d => d.ID_VentaNavigation).WithMany(p => p.DetailSalesClients)
                .HasForeignKey(d => d.ID_Venta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetailSales_Sales");
        });

        modelBuilder.Entity<DetalleListaNegra>(entity =>
        {
            entity.HasKey(e => e.IdDeuda).HasName("PK__DetalleL__7F8C86B128308E54");

            entity.ToTable("DetalleListaNegra");

            entity.Property(e => e.IdEstado).HasDefaultValue(1);
            entity.Property(e => e.Precio).HasColumnType("money");
            entity.Property(e => e.fechaCompra).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.DetalleListaNegras)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleListaNegra_EstadoProducto");

            entity.HasOne(d => d.IdListadoNavigation).WithMany(p => p.DetalleListaNegras)
                .HasForeignKey(d => d.IdListado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Lista");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetalleListaNegras)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Producto");
        });

        modelBuilder.Entity<EstadoProducto>(entity =>
        {
            entity.HasKey(e => e.IdEstado).HasName("PK__EstadoPr__FBB0EDC1B967456E");

            entity.ToTable("EstadoProducto");

            entity.Property(e => e.Descripcion).HasMaxLength(50);
        });

        modelBuilder.Entity<EstadosDeudore>(entity =>
        {
            entity.HasKey(e => e.IdEstado).HasName("PK__EstadosD__FBB0EDC1ABFF7B22");

            entity.Property(e => e.Descripcion).HasMaxLength(100);
        });

        modelBuilder.Entity<ListaNegra>(entity =>
        {
            entity.HasKey(e => e.IdListado).HasName("PK__ListaNeg__9C1022A85968EFE1");

            entity.ToTable("ListaNegra");

            entity.Property(e => e.Deuda).HasColumnType("money");
            entity.Property(e => e.FechaVenta).HasColumnType("datetime");

            entity.HasOne(d => d.IdCompradorNavigation).WithMany(p => p.ListaNegraIdCompradorNavigations)
                .HasForeignKey(d => d.IdComprador)
                .HasConstraintName("FK_IdComprador");

            entity.HasOne(d => d.IdConsumidorNavigation).WithMany(p => p.ListaNegraIdConsumidorNavigations)
                .HasForeignKey(d => d.IdConsumidor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Consumidor");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.ListaNegras)
                .HasForeignKey(d => d.IdEstado)
                .HasConstraintName("FK_ListaNegra_EstadosDeudores");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ID_Product).HasName("PK__Products__522DE496C4200F8A");

            entity.Property(e => e.Product_Name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Product_Prices).HasColumnType("money");
            entity.Property(e => e.Product_Provider)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Product_buyed).HasColumnType("money");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Roles__3213E83FC6FA275C");

            entity.Property(e => e.Rol).HasMaxLength(15);
        });

        modelBuilder.Entity<SalesClientResume>(entity =>
        {
            entity.HasKey(e => e.ID_Sales).HasName("PK__SalesCli__853C82F8EA2B42AC");

            entity.ToTable("SalesClientResume");

            entity.Property(e => e.Total).HasColumnType("money");

            entity.HasOne(d => d.ID_UsuarioNavigation).WithMany(p => p.SalesClientResumes)
                .HasForeignKey(d => d.ID_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesClientResume_Consumidores");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.idUser).HasName("PK__Usuarios__3717C9828326C28E");

            entity.Property(e => e.Passwords).HasMaxLength(75);
            entity.Property(e => e.RefreshToken).HasMaxLength(200);
            entity.Property(e => e.RefreshTokenExpiryTime).HasColumnType("datetime");
            entity.Property(e => e.Users).HasMaxLength(30);

            entity.HasOne(d => d.idRoleNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.idRole)
                .HasConstraintName("FK_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
