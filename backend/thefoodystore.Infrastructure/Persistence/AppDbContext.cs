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
            });
        }
    }
}
