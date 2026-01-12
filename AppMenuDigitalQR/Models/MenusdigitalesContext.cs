using System;
using System.Collections.Generic;
using AppMenuDigitalQR.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace AppMenuDigitalQR.Models;

public partial class MenusdigitalesContext : DbContext
{
    public MenusdigitalesContext()
    {
    }

    public MenusdigitalesContext(DbContextOptions<MenusdigitalesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorias> Categorias { get; set; }

    public virtual DbSet<Menus> Menus { get; set; }

    public virtual DbSet<Productos> Productos { get; set; }

    public virtual DbSet<RefreshTokens> RefreshTokens { get; set; }

    public virtual DbSet<Restaurantes> Restaurantes { get; set; }

    public virtual DbSet<Solicitudesregistro> Solicitudesregistro { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=root;database=menusdigitales", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.43-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Categorias>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PRIMARY");

            entity.ToTable("categorias");

            entity.HasIndex(e => e.IdMenu, "IdMenu");

            entity.Property(e => e.NombreCategoria).HasMaxLength(100);

            entity.HasOne(d => d.IdMenuNavigation).WithMany(p => p.Categorias)
                .HasForeignKey(d => d.IdMenu)
                .HasConstraintName("categorias_ibfk_1");
        });

        modelBuilder.Entity<Menus>(entity =>
        {
            entity.HasKey(e => e.IdMenu).HasName("PRIMARY");

            entity.ToTable("menus");

            entity.HasIndex(e => e.IdRestaurante, "IdRestaurante").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreMenu).HasMaxLength(100);

            entity.HasOne(d => d.IdRestauranteNavigation).WithOne(p => p.Menus)
                .HasForeignKey<Menus>(d => d.IdRestaurante)
                .HasConstraintName("menus_ibfk_1");
        });

        modelBuilder.Entity<Productos>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PRIMARY");

            entity.ToTable("productos");

            entity.HasIndex(e => e.IdCategoria, "IdCategoria");

            entity.Property(e => e.Descripcion).HasColumnType("text");
            entity.Property(e => e.ImagenUrl).HasMaxLength(255);
            entity.Property(e => e.NombreProducto).HasMaxLength(150);
            entity.Property(e => e.Precio).HasPrecision(10, 2);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .HasConstraintName("productos_ibfk_1");
        });

        modelBuilder.Entity<RefreshTokens>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("refresh_tokens");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Creado)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("creado");
            entity.Property(e => e.Expiracion)
                .HasColumnType("datetime")
                .HasColumnName("expiracion");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Token)
                .HasMaxLength(500)
                .HasColumnName("token");
            entity.Property(e => e.Usado).HasColumnName("usado");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.RefreshTokens)
                .HasForeignKey<RefreshTokens>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("idusuario");
        });

        modelBuilder.Entity<Restaurantes>(entity =>
        {
            entity.HasKey(e => e.IdRestaurante).HasName("PRIMARY");

            entity.ToTable("restaurantes");

            entity.HasIndex(e => e.IdUsuario, "IdUsuario");

            entity.HasIndex(e => e.UrlQr, "UrlQR").IsUnique();

            entity.Property(e => e.Direccion).HasMaxLength(255);
            entity.Property(e => e.NombreRestaurante).HasMaxLength(150);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.UrlQr).HasColumnName("UrlQR");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Restaurantes)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("restaurantes_ibfk_1");
        });

        modelBuilder.Entity<Solicitudesregistro>(entity =>
        {
            entity.HasKey(e => e.IdSolicitud).HasName("PRIMARY");

            entity.ToTable("solicitudesregistro");

            entity.HasIndex(e => e.CorreoElectronico, "UQ_SolicitudesRegistro_Correo").IsUnique();

            entity.Property(e => e.CorreoElectronico).HasMaxLength(150);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pendiente'");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreRestaurante).HasMaxLength(100);
            entity.Property(e => e.Observaciones).HasMaxLength(255);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.CorreoElectronico, "Correo").IsUnique();

            entity.Property(e => e.Contraseña).HasMaxLength(255);
            entity.Property(e => e.CorreoElectronico).HasMaxLength(100);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ImagenPerfil).HasMaxLength(45);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Rol).HasColumnType("enum('Administrador','Restaurante')");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
