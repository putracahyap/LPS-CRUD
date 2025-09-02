using LPS_CRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace LPS_CRUD.Data;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Buku> Bukus { get; set; }

    public virtual DbSet<JenisBuku> JenisBukus { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Buku>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Buku__3214EC07ACFED47E");

            entity.ToTable("Buku");

            entity.Property(e => e.Judul)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Penulis)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TanggalRilis).HasColumnType("datetime");

            entity.HasOne(d => d.JenisBuku).WithMany(p => p.Bukus)
                .HasForeignKey(d => d.JenisBukuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Buku_JenisBuku");
        });

        modelBuilder.Entity<JenisBuku>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__JenisBuk__3214EC0757FC0708");

            entity.ToTable("JenisBuku");

            entity.Property(e => e.Jenis)
                .HasMaxLength(50)
                .IsUnicode(false);
        });
    }
}