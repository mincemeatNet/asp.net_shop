using Shop.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Shop.Data
{
    public class AppDBContent : DbContext // класс который работает с базой данной
    {



        public AppDBContent(DbContextOptions<AppDBContent> options) : base(options)
        {

        }
        // регистрируем таблицы бд которые нам нужны
        public DbSet<Car> Car { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<ShopCartItem> ShopCartItem { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.HasIndex(u => u.email).IsUnique();
                entity.Property(u => u.email).HasMaxLength(100).IsRequired();
                entity.Property(u => u.passwordHash).IsRequired();
                entity.Property(u => u.createdAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.name).HasColumnType("nvarchar(max)").IsRequired(false);
                entity.Property(o => o.surName).HasColumnType("nvarchar(max)").IsRequired(false);
                entity.Property(o => o.adress).HasColumnType("nvarchar(max)").IsRequired(false);
                entity.Property(o => o.phone).HasColumnType("nvarchar(max)").IsRequired(false);
                entity.Property(o => o.email).HasColumnType("nvarchar(max)").IsRequired(false);
                entity.Property(o => o.paymentStatus).HasDefaultValue("Pending");
                entity.Property(o => o.StripeSessionId).IsRequired(false);
                entity.HasOne(o => o.user)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.userId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

    }
}
