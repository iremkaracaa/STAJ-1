using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace STAJ1.Models
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Rol> Rol { get; set; }
        public virtual DbSet<Basvurular> Basvurulars { get; set; }
        public virtual DbSet<Reference> References { get; set; }
        public virtual DbSet<Kullanicilar> Kullanicilar { get; set; }

        // ❗ YANLIŞ OLAN Map sınıfı yerine DOĞRUSU MapFeature
        public DbSet<MapFeature> MapFeatures { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer(
                "Server=.;Database=gsbstajDB;Trusted_Connection=True;TrustServerCertificate=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Basvurular>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("Basvurular");

                entity.Property(e => e.BasvuranBirim).HasMaxLength(100);
                entity.Property(e => e.BasvuruDonemi).HasMaxLength(50);
                entity.Property(e => e.BasvuruDurumu).HasMaxLength(50);
                entity.Property(e => e.BasvuruYapilanProje).HasMaxLength(100);
                entity.Property(e => e.BasvuruYapilanTur).HasMaxLength(100);
                entity.Property(e => e.HibeTutari).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.KatilimciTuru).HasMaxLength(100);
                entity.Property(e => e.ProjeAdi).HasMaxLength(150);
            });

            modelBuilder.Entity<Reference>().ToTable("Reference");

            base.OnModelCreating(modelBuilder);
        }
    }
}
