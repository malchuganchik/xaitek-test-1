using Microsoft.EntityFrameworkCore;
using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Infrastructure.Data
{
    public class ElectronicsStoreDbContext : DbContext
    {
        public ElectronicsStoreDbContext(DbContextOptions<ElectronicsStoreDbContext> options)
            : base(options)
        {
        }

        public DbSet<Catalog> Catalogs { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PriceList> PriceLists { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Branch> Branches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PriceList>()
                .HasOne(p => p.Product)
                .WithMany(p => p.PriceLists)
                .HasForeignKey(p => p.ProductId);

            modelBuilder.Entity<PriceList>()
                .Property(p => p.EffectiveDate)
                .HasColumnType("timestamp without time zone");

            modelBuilder.Entity<PriceList>()
                .Property(p => p.EndDate)
                .HasColumnType("timestamp without time zone");

            modelBuilder.Entity<Inventory>()
                .HasKey(i => new { i.BranchId, i.ProductId });

            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Branch)
                .WithMany(b => b.Inventories)
                .HasForeignKey(i => i.BranchId);

            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Product)
                .WithMany(p => p.Inventories)
                .HasForeignKey(i => i.ProductId);
        }
    }
}

