using ATHR.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ATHR.Infrastructure.Data
{
    // بنورث من IdentityDbContext عشان ينزل جداول المستخدمين والباسوردات جاهزة
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // تحويل الكلاسات لجداول في الداتابيز
        public DbSet<Perfume> Perfumes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // تحديد العلاقة بين المستخدم وسلة المشتريات (كل مستخدم ليه سلة واحدة)
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.ShoppingCart)
                .WithOne(s => s.User)
                .HasForeignKey<ShoppingCart>(s => s.UserId);
        }
    }
}