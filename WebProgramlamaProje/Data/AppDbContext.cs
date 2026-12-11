using WebProgramlamaProje.Models;
using Microsoft.EntityFrameworkCore;

namespace WebProgramlamaProje.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AsiKaydi> AsiKayitlari { get; set; }
        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<HayvanSahibi> HayvanSahipleri { get; set; }   
        public DbSet<MusaitZamanlar> MusaitZamanlar { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<Veteriner> Veterinerler { get; set; }
        public DbSet<Klinik> Klinikler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Veteriner>().HasMany(v => v.hizmet).WithMany();
            modelBuilder.Entity<HayvanSahibi>().HasData(new HayvanSahibi { id = 1, ad = "Üye", soyad = "Üye " });
        }
    }
}
