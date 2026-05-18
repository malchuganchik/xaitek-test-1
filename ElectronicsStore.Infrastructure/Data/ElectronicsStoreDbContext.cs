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
        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationItem> ReservationItems { get; set; }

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

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(user => user.Username).IsUnique();
                entity.HasIndex(user => user.Email).IsUnique();

                entity.Property(user => user.Username).HasMaxLength(50).IsRequired();
                entity.Property(user => user.Email).HasMaxLength(256).IsRequired();
                entity.Property(user => user.PasswordHash).HasMaxLength(256).IsRequired();
                entity.Property(user => user.Role).HasMaxLength(32).IsRequired();
                entity.Property(user => user.CreatedAt).HasColumnType("timestamp with time zone");
            });

            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasIndex(cart => cart.UserId).IsUnique();
                entity.Property(cart => cart.CreatedAt).HasColumnType("timestamp with time zone");

                entity.HasOne(cart => cart.User)
                    .WithOne(user => user.Cart)
                    .HasForeignKey<Cart>(cart => cart.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasIndex(item => new { item.CartId, item.ProductId }).IsUnique();
                entity.Property(item => item.UnitPrice).HasColumnType("numeric(18,2)");

                entity.HasOne(item => item.Cart)
                    .WithMany(cart => cart.Items)
                    .HasForeignKey(item => item.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(item => item.Product)
                    .WithMany(product => product.CartItems)
                    .HasForeignKey(item => item.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.Property(reservation => reservation.CreatedAt).HasColumnType("timestamp with time zone");
                entity.Property(reservation => reservation.TotalPrice).HasColumnType("numeric(18,2)");

                entity.HasOne(reservation => reservation.User)
                    .WithMany(user => user.Reservations)
                    .HasForeignKey(reservation => reservation.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ReservationItem>(entity =>
            {
                entity.Property(item => item.UnitPrice).HasColumnType("numeric(18,2)");

                entity.HasOne(item => item.Reservation)
                    .WithMany(reservation => reservation.Items)
                    .HasForeignKey(item => item.ReservationId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(item => item.Product)
                    .WithMany(product => product.ReservationItems)
                    .HasForeignKey(item => item.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(item => item.Branch)
                    .WithMany(branch => branch.ReservationItems)
                    .HasForeignKey(item => item.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
