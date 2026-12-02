using Microsoft.EntityFrameworkCore;
using SikayetTakipAPI.Models.Entities;

namespace SikayetTakipAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Departman> Departmanlar { get; set; }
        public DbSet<Sikayet> Sikayetler { get; set; }
        public DbSet<DurumGecmisi> DurumGecmisleri { get; set; }
        public DbSet<SikayetDestek> SikayetDestekler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Sikayet -> OlusturanUser (Restrict: kullanıcı silinirse şikayet silinmesin)
            modelBuilder.Entity<Sikayet>()
                .HasOne(s => s.OlusturanUser)
                .WithMany(u => u.OlusturulanSikayetler)
                .HasForeignKey(s => s.OlusturanUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sikayet -> AtananPersonel (Restrict, çünkü aynı tabloya 2. FK)
            modelBuilder.Entity<Sikayet>()
                .HasOne(s => s.AtananPersonel)
                .WithMany(u => u.AtananSikayetler)
                .HasForeignKey(s => s.AtananPersonelId)
                .OnDelete(DeleteBehavior.Restrict);

            // DurumGecmisi -> DegistirenUser (Restrict)
            modelBuilder.Entity<DurumGecmisi>()
                .HasOne(d => d.DegistirenUser)
                .WithMany()
                .HasForeignKey(d => d.DegistirenUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SikayetDestek>()
                .HasIndex(sd => new { sd.SikayetId, sd.UserId })
                .IsUnique();

            modelBuilder.Entity<SikayetDestek>()
                .HasOne(sd => sd.Sikayet)
                .WithMany()
                .HasForeignKey(sd => sd.SikayetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SikayetDestek>()
                .HasOne(sd => sd.User)
                .WithMany()
                .HasForeignKey(sd => sd.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}