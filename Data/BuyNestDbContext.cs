using BuyNest.API.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BuyNest.API.Data
{
    public class BuyNestDbContext : DbContext
    {
        // ✅ Static fixed date (no dynamic value, won’t trigger warnings)
        private static readonly DateTime SeedDate = new DateTime(2025, 9, 9, 12, 0, 0, DateTimeKind.Utc);

        public BuyNestDbContext(DbContextOptions<BuyNestDbContext> options) : base(options) { }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<RoleType> RoleTypes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ClassType> ClassTypes { get; set; }
        public DbSet<TypeCddmt> TypeCddmts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------------- RELATIONSHIPS ----------------
            // (same as your code, unchanged)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Seller)
                .WithMany()
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.OrderStatus)
                .WithMany()
                .HasForeignKey(o => o.OrderStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Customer)
                .WithMany()
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Product)
                .WithMany()
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.PaymentType)
                .WithMany()
                .HasForeignKey(p => p.PaymentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TypeCddmt>()
                .HasOne(t => t.ClassType)
                .WithMany(c => c.TypeCodes)
                .HasForeignKey(t => t.ClassTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------------- SEED DATA ----------------

            // Roles
            modelBuilder.Entity<RoleType>().HasData(
                new RoleType { RoleId = 1, Name = "Admin", Description = "System Administrator" },
                new RoleType { RoleId = 2, Name = "Seller", Description = "Product Seller" },
                new RoleType { RoleId = 3, Name = "Customer", Description = "End Customer" }
            );

            // ClassTypes
            modelBuilder.Entity<ClassType>().HasData(
                new ClassType { ClassTypeId = 1, Name = "PaymentType", Description = "Types of payments" },
                new ClassType { ClassTypeId = 2, Name = "OrderStatus", Description = "Order status values" }
            );

            // TypeCddmts
            modelBuilder.Entity<TypeCddmt>().HasData(
                // Payment Types
                new TypeCddmt { TypeCddmtId = 1, ClassTypeId = 1, Code = "COD", Description = "Cash on Delivery" },
                new TypeCddmt { TypeCddmtId = 2, ClassTypeId = 1, Code = "UPI", Description = "UPI Payment" },
                new TypeCddmt { TypeCddmtId = 3, ClassTypeId = 1, Code = "CARD", Description = "Credit/Debit Card" },
                new TypeCddmt { TypeCddmtId = 4, ClassTypeId = 1, Code = "WALLET", Description = "Wallet Payment" },
                // Order Statuses
                new TypeCddmt { TypeCddmtId = 5, ClassTypeId = 2, Code = "PENDING", Description = "Order placed, waiting" },
                new TypeCddmt { TypeCddmtId = 6, ClassTypeId = 2, Code = "SHIPPED", Description = "Order shipped" },
                new TypeCddmt { TypeCddmtId = 7, ClassTypeId = 2, Code = "DELIVERED", Description = "Order delivered" },
                new TypeCddmt { TypeCddmtId = 8, ClassTypeId = 2, Code = "CANCELLED", Description = "Order cancelled" }
            );

            // Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Electronics", CreatedDate = SeedDate },
                new Category { CategoryId = 2, Name = "Fashion", CreatedDate = SeedDate },
                new Category { CategoryId = 3, Name = "Home Appliances", CreatedDate = SeedDate }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Name = "System Admin", Email = "admin@buynest.com", PasswordHash = "admin123", RoleId = 1, CreatedDate = SeedDate },
                new User { UserId = 2, Name = "Seller One", Email = "seller@buynest.com", PasswordHash = "seller123", RoleId = 2, CreatedDate = SeedDate },
                new User { UserId = 3, Name = "Customer One", Email = "customer@buynest.com", PasswordHash = "customer123", RoleId = 3, CreatedDate = SeedDate }
            );

            // Products
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Smartphone", Price = 19999, Stock = 50, CategoryId = 1, SellerId = 2, CreatedDate = SeedDate },
                new Product { ProductId = 2, Name = "Jeans", Price = 1499, Stock = 100, CategoryId = 2, SellerId = 2, CreatedDate = SeedDate },
                new Product { ProductId = 3, Name = "Microwave Oven", Price = 7999, Stock = 20, CategoryId = 3, SellerId = 2, CreatedDate = SeedDate }
            );

            // Carts
            modelBuilder.Entity<Cart>().HasData(
                new Cart { CartId = 1, CustomerId = 3, ProductId = 1, Quantity = 1, CreatedDate = SeedDate },
                new Cart { CartId = 2, CustomerId = 3, ProductId = 2, Quantity = 2, CreatedDate = SeedDate }
            );
        }
    }
}
