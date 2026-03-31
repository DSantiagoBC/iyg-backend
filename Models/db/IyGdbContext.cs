using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace iyg_backend.Models.db;

public partial class IyGdbContext : DbContext
{
    public IyGdbContext()
    {
    }

    public IyGdbContext(DbContextOptions<IyGdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TRepositorio> TRepositorios { get; set; }

    public virtual DbSet<TSconceptosXcto> TSconceptosXctos { get; set; }

    public virtual DbSet<TTercero> TTerceros { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:IyGDB");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TRepositorio>(entity =>
        {
            entity.HasKey(e => e.IdRepositorio).HasName("PK__T_Reposi__83990521A6BF2730");

            entity.ToTable("T_Repositorio");

            entity.Property(e => e.IdRepositorio).HasColumnName("Id_Repositorio");
            entity.Property(e => e.DetalleMov)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Detalle_Mov");
            entity.Property(e => e.FechaMov).HasColumnName("Fecha_Mov");
            entity.Property(e => e.IdTercero)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Id_Tercero");
            entity.Property(e => e.ImpuestoPrcMov)
                .HasColumnType("decimal(5, 4)")
                .HasColumnName("ImpuestoPrc_Mov");
            entity.Property(e => e.PeriodicidadMov)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Periodicidad_Mov");
            entity.Property(e => e.SubConceptoMov)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SubConcepto_Mov");
            entity.Property(e => e.TipoMov)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Tipo_Mov");
            entity.Property(e => e.TipoMovRoE)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Tipo_Mov_RoE");
            entity.Property(e => e.ValorMov)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Valor_Mov");

            entity.HasOne(d => d.IdTerceroNavigation).WithMany(p => p.TRepositorios)
                .HasForeignKey(d => d.IdTercero)
                .HasConstraintName("FK__T_Reposit__Id_Te__6A30C649");

            entity.HasOne(d => d.SubConceptoMovNavigation).WithMany(p => p.TRepositorios)
                .HasForeignKey(d => d.SubConceptoMov)
                .HasConstraintName("FK__T_Reposit__SubCo__6B24EA82");

            entity.HasOne(d => d.User).WithMany(p => p.TRepositorios)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__T_Reposit__UserI__693CA210");
        });

        modelBuilder.Entity<TSconceptosXcto>(entity =>
        {
            entity.HasKey(e => e.SubConceptoMov).HasName("PK__T_SConce__799797122B5B1009");

            entity.ToTable("T_SConceptosXCto");

            entity.Property(e => e.SubConceptoMov)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SubConcepto_Mov");
            entity.Property(e => e.ConceptoSubC)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Concepto_SubC");
            entity.Property(e => e.TipoMov)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Tipo_Mov");
        });

        modelBuilder.Entity<TTercero>(entity =>
        {
            entity.HasKey(e => e.IdTercero).HasName("PK__T_Tercer__11892711F530BF64");

            entity.ToTable("T_Tercero");

            entity.Property(e => e.IdTercero)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Id_Tercero");
            entity.Property(e => e.AuxTxtTrcro)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Aux_TXT_Trcro");
            entity.Property(e => e.AuxValorTrcro)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Aux_Valor_Trcro");
            entity.Property(e => e.IndustriaTercero)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Industria_Tercero");
            entity.Property(e => e.NomTercero)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("Nom_Tercero");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C5590B57B");

            entity.ToTable("User");

            entity.HasIndex(e => e.UserName, "AK_UserName").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password)
                .HasMaxLength(32)
                .IsFixedLength();
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
