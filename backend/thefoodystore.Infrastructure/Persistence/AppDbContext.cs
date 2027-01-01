using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Domain.Entities;

namespace thefoodystore.Infrastructure.Persistence
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
                {
                    
                }
        public DbSet<Cuisine> Cuisines => Set<Cuisine>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cuisine>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(80);
                entity.Property(c => c.Slug).IsRequired().HasMaxLength(80);
                entity.HasIndex(c => c.Name).IsUnique();
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(120);
                entity.Property(r => r.Slug).IsRequired().HasMaxLength(120);
                entity.Property(r => r.Description).HasMaxLength(500);
                entity.Property(r => r.City).IsRequired().HasMaxLength(80);
                entity.Property(r => r.MinimumOrderAmount).HasPrecision(10, 2);

                entity.HasIndex(r => r.Slug).IsUnique();

                entity.HasOne(r => r.Cuisine)
                    .WithMany(c => c.Restaurants)
                    .HasForeignKey(r => r.CuisineId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.OwnerUser)
                    .WithMany()
                    .HasForeignKey(r => r.OwnerUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(120);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(512);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(50);
                entity.HasIndex(r => r.Name).IsUnique();
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });
                entity.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(rt => rt.Id);
                entity.Property(rt => rt.TokenHash).IsRequired().HasMaxLength(128);
                entity.Property(rt => rt.ReplacedByTokenHash).HasMaxLength(128);
                entity.HasIndex(rt => rt.TokenHash).IsUnique();
                entity.HasOne(rt => rt.User)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(rt => rt.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Label).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Line1).IsRequired().HasMaxLength(200);
                entity.Property(a => a.City).IsRequired().HasMaxLength(80);
                entity.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);
                entity.HasOne(a => a.User)
                    .WithMany()
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MenuCategory>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(80);
                entity.HasOne(c => c.Restaurant)
                    .WithMany()
                    .HasForeignKey(c => c.RestaurantId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Name).IsRequired().HasMaxLength(120);
                entity.Property(i => i.Description).HasMaxLength(400);
                entity.Property(i => i.Price).HasPrecision(10, 2);
                entity.HasOne(i => i.MenuCategory)
                    .WithMany(c => c.Items)
                    .HasForeignKey(i => i.MenuCategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.IdempotencyKey).IsRequired().HasMaxLength(100);
                entity.Property(o => o.DeliveryAddressSnapshot).IsRequired().HasMaxLength(400);
                entity.Property(o => o.Status).IsRequired().HasMaxLength(40);
                entity.Property(o => o.SubtotalAmount).HasPrecision(10, 2);
                entity.Property(o => o.DeliveryFee).HasPrecision(10, 2);
                entity.Property(o => o.TaxAmount).HasPrecision(10, 2);
                entity.Property(o => o.TotalAmount).HasPrecision(10, 2);

                entity.HasIndex(o => new { o.CustomerId, o.IdempotencyKey }).IsUnique();

                entity.HasOne(o => o.Customer)
                    .WithMany()
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Restaurant)
                    .WithMany()
                    .HasForeignKey(o => o.RestaurantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.ItemNameSnapshot).IsRequired().HasMaxLength(120);
                entity.Property(oi => oi.UnitPriceSnapshot).HasPrecision(10, 2);
                entity.Property(oi => oi.LineTotal).HasPrecision(10, 2);

                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.Items)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
