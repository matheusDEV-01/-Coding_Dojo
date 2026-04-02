using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.BdContextUniverso;

public partial class UniversoContext : DbContext
{
    public UniversoContext()
    {
    }

    public UniversoContext(DbContextOptions<UniversoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Equipe> Equipes { get; set; }

    public virtual DbSet<Heroi> Herois { get; set; }

    public virtual DbSet<Missao> Missaos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=UniversoHerois;Trusted_Connection=True;TrustServerCertificate\n=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipe>(entity =>
        {
            entity.HasKey(e => e.EquipeId).HasName("PK__Equipe__DC0A3743B32B0EA4");

            entity.Property(e => e.EquipeId).HasDefaultValueSql("(newid())");
        });

        modelBuilder.Entity<Heroi>(entity =>
        {
            entity.HasKey(e => e.HeroiId).HasName("PK__Heroi__3A675C810BC0090D");

            entity.Property(e => e.HeroiId).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.EquipeNavigation).WithMany(p => p.Herois).HasConstraintName("FK__Heroi__Equipe__60A75C0F");
        });

        modelBuilder.Entity<Missao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Missao__3214EC0778EEF681");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.EquipeNavigation).WithMany(p => p.Missaos).HasConstraintName("FK__Missao__Equipe__656C112C");

            entity.HasOne(d => d.HeroiNavigation).WithMany(p => p.Missaos).HasConstraintName("FK__Missao__Heroi__6477ECF3");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
