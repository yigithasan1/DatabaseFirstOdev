using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirstOdev.Models;

public partial class OdevContext : DbContext
{
    public OdevContext()
    {
    }

    public OdevContext(DbContextOptions<OdevContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Hizmet> Hizmets { get; set; }

    public virtual DbSet<Sektor> Sektors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=DatabaseFirstOdevDB;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hizmet>(entity =>
        {
            entity.HasKey(e => e.HizmetId).HasName("PK__Hizmet__D593DDFD5BFB163F");

            entity.ToTable("Hizmet");

            entity.Property(e => e.HizmetAdi).HasMaxLength(100);
            entity.Property(e => e.Ucret).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Sektor).WithMany(p => p.Hizmets)
                .HasForeignKey(d => d.SektorId)
                .HasConstraintName("FK__Hizmet__SektorId__398D8EEE");
        });

        modelBuilder.Entity<Sektor>(entity =>
        {
            entity.HasKey(e => e.SektorId).HasName("PK__Sektor__C0125852718CF004");

            entity.ToTable("Sektor");

            entity.Property(e => e.SektorAdi).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
