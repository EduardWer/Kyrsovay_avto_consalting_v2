using Microsoft.EntityFrameworkCore;
using Auto_shop_api.Models;

namespace Auto_shop_api
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<Generation> Generations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<CarFeature> CarFeatures { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        
        public DbSet<AdvertisementDetail> AdvertisementDetails { get; set; }
        
        public DbSet<CarFullDetail> CarFullDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdvertisementDetail>()
                .HasNoKey()
                .ToView("advertisement_details");

            

            modelBuilder.Entity<CarFullDetail>()
                .HasNoKey()
                .ToView("car_full_details");
            
            // Составной ключ для CarFeature
            modelBuilder.Entity<CarFeature>()
                .HasKey(cf => new { cf.CarId, cf.FeatureId });

            // Составной ключ для Favorite
            modelBuilder.Entity<Favorite>()
                .HasKey(f => new { f.UserId, f.CarId });

            // Уникальное ограничение для CarId в Advertisement
            modelBuilder.Entity<Advertisement>()
                .HasIndex(a => a.CarId)
                .IsUnique();

            // Уникальное ограничение для CarId в Purchase
            modelBuilder.Entity<Purchase>()
                .HasIndex(p => p.CarId)
                .IsUnique();

         
           

           
      
           

          

         

            // Проверочные ограничения через Fluent API
            modelBuilder.Entity<Model>()
                .Property(m => m.VehicleType)
                .HasConversion<string>();

            modelBuilder.Entity<Car>()
                .Property(c => c.Transmission)
                .HasConversion<string>();

            modelBuilder.Entity<Car>()
                .Property(c => c.DriveType)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
                .Property(u => u.UserType)
                .HasConversion<string>();

            modelBuilder.Entity<Purchase>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Feature>()
                .Property(f => f.FeatureType)
                .HasConversion<string>();
        }
    }
}