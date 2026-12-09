
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace NeoAPI.Models.Crp;

public partial class CrpContext : DbContext
{
    public CrpContext()
    {
    }

    public CrpContext(DbContextOptions<CrpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<OperacionesReal> OperacionesReals { get; set; }

    public virtual DbSet<PresupueMe> PresupueMes { get; set; }

    public virtual DbSet<Proyecto> Proyectos { get; set; }

    public virtual DbSet<RealFinanza> RealFinanzas { get; set; }

    public virtual DbSet<RolCrp> RolCrps { get; set; }

    public virtual DbSet<UsuarioCrp> UsuarioCrps { get; set; }

    public virtual DbSet<UsuarioEmpresa> UsuarioEmpresas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // La conexión se configura desde Program.cs.
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.IdDepartamento);

            entity.ToTable("Departamento", "crp");

            entity.HasIndex(
                e => new { e.IdEmpresa, e.IdDepartamento },
                "UQ_Departamento_Empresa"
            ).IsUnique();

            entity.Property(e => e.IdEmpresa)
                .HasColumnName("IdEmpresa");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne<Empresa>()
                .WithMany(e => e.Departamentos)
                .HasForeignKey(e => e.IdEmpresa)
                .HasPrincipalKey(e => e.IdEmpresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Departamento_Empresa");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa)
                .HasName("PK_Empresa");

            entity.ToTable("Empresas", "crp");

            entity.Property(e => e.Descripción)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.FechaCrea)
                .HasColumnType("datetime");

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OperacionesReal>(entity =>
        {
            entity.HasKey(e => e.IdOperacion);

            entity.ToTable("Operaciones_Real", "crp");

            entity.HasIndex(
                e => e.IdPresupuestoMensual,
                "UQ_OPERACIONES_PRESUPUESTO"
            ).IsUnique();

            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime");

            entity.Property(e => e.Observaciones)
                .HasMaxLength(200);

            entity.HasOne(d => d.IdPresupuestoMensualNavigation)
                .WithOne(p => p.OperacionesReal)
                .HasForeignKey<OperacionesReal>(
                    d => d.IdPresupuestoMensual
                )
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OPERACIONES_PRESUPUESTO");
        });

        modelBuilder.Entity<PresupueMe>(entity =>
        {
            entity.HasKey(e => e.IdPresupuestoMensual)
                .HasName("PK_PRESUPUESTO_MENSUAL");

            entity.ToTable("Presupue_Mes", "crp");

            entity.HasIndex(
                e => new { e.IdProyecto, e.Mes },
                "UQ_PRESUPUESTO_PROYECTO_MES"
            ).IsUnique();

            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdProyectoNavigation)
                .WithMany(p => p.PresupueMes)
                .HasForeignKey(d => d.IdProyecto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Presupuesto_Total");
        });

        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.HasKey(e => e.IdProyecto);

            entity.ToTable("Proyecto", "crp");

            entity.Property(e => e.Anio)
                .HasColumnName("anio");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.Property(e => e.FechaCrea)
                .HasColumnType("datetime");

            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.Property(e => e.PresupuestoTotal)
                .HasColumnName("Presupuesto_Total");

            entity.HasOne(d => d.Departamento)
                .WithMany(p => p.Proyectos)
                .HasPrincipalKey(p => new
                {
                    p.IdEmpresa,
                    p.IdDepartamento
                })
                .HasForeignKey(d => new
                {
                    d.IdEmpresa,
                    d.IdDepartamento
                })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Proyecto_Empresa_Departamento");
        });

        modelBuilder.Entity<RealFinanza>(entity =>
        {
            entity.HasKey(e => e.IdFinanzas);

            entity.ToTable("Real_Finanzas", "crp");

            entity.HasIndex(
                e => e.IdPresupuestoMensual,
                "UQ_FINANZAS_PRESUPUESTO"
            ).IsUnique();

            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime");

            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPresupuestoMensualNavigation)
                .WithOne(p => p.RealFinanza)
                .HasForeignKey<RealFinanza>(
                    d => d.IdPresupuestoMensual
                )
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FINANZAS_PRESUPUESTO");
        });

        modelBuilder.Entity<RolCrp>(entity =>
        {
            entity.HasKey(e => e.Idrol)
                .HasName("PK__Rol__A681ACB6D0C2A82F");

            entity.ToTable("RolCrp", "crp");

            entity.Property(e => e.Idrol)
                .HasColumnName("IDRol");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);

            entity.Property(e => e.Nombre)
                .HasMaxLength(100);
        });

        modelBuilder.Entity<UsuarioCrp>(entity =>
        {
            entity.HasKey(e => e.Idusuario)
                .HasName("PK__Usuario__52311169A841AE00");

            entity.ToTable("UsuarioCrp", "crp");

            entity.HasIndex(e => e.Correo, "UQ_Usuario_Correo")
                .IsUnique();

            entity.Property(e => e.Idusuario)
                .HasColumnName("IDUsuario");

            entity.Property(e => e.Apellido)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Contraseña)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Correo)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Usuario)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UsuarioEmpresa>(entity =>
        {
            entity.HasKey(e => e.IdusuarioEmpresa)
                .HasName("PK__UsuarioE__7B63A9485F636AC8");

            entity.ToTable("UsuarioEmpresa", "crp");

            entity.HasIndex(
                e => new { e.Idusuario, e.Idempresa },
                "UQ_UsuarioEmpresa"
            ).IsUnique();

            entity.Property(e => e.IdusuarioEmpresa)
                .HasColumnName("IDUsuarioEmpresa");

            entity.Property(e => e.Idempresa)
                .HasColumnName("IDEmpresa");

            entity.Property(e => e.Idrol)
                .HasColumnName("IDRol");

            entity.Property(e => e.Idusuario)
                .HasColumnName("IDUsuario");

            // Nueva relación con Departamento
            entity.HasOne(d => d.IdDepartamentoNavigation)
                .WithMany(p => p.UsuarioEmpresas)
                .HasForeignKey(d => d.IdDepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioEmpresa_Departamento");

            // Relación con Empresa
            entity.HasOne(d => d.IdempresaNavigation)
                .WithMany(p => p.UsuarioEmpresas)
                .HasForeignKey(d => d.Idempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioEmpresa_Empresa");

            // Relación con Rol
            entity.HasOne(d => d.IdrolNavigation)
                .WithMany(p => p.UsuarioEmpresas)
                .HasForeignKey(d => d.Idrol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioEmpresa_Rol");

            // Relación con Usuario
            entity.HasOne(d => d.IdusuarioNavigation)
                .WithMany(p => p.UsuarioEmpresas)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioEmpresa_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
