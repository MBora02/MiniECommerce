using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniECommerce.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Context
{
    public class AppDbContext:IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {   
        }
        public DbSet<Profile> Profiles { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Announcement> Announcements { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<Contact> Contacts { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // One User -> One Profile
            builder.Entity<ApplicationUser>()
                .HasOne(x => x.Profile)
                .WithOne(x => x.User)
                .HasForeignKey<Profile>(x => x.UserId);

            // Category -> Products
            builder.Entity<Product>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Profile -> Orders
            builder.Entity<Order>()
                .HasOne(x => x.Profile)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product -> Orders
            builder.Entity<Order>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Profile -> Favorites
            builder.Entity<Favorite>()
                .HasOne(x => x.Profile)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product -> Favorites
            builder.Entity<Favorite>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Profile -> Contacts
            builder.Entity<Contact>()
                .HasOne(x => x.Profile)
                .WithMany(x => x.Contacts)
                .HasForeignKey(x => x.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            builder.Entity<Product>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);
        }
    }
}