using DAL.EF.Configurations;
using DAL.EF.Extensions;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF
{
    public class WebStoreDBContext : DbContext
    {
        public WebStoreDBContext(DbContextOptions<WebStoreDBContext> options) : base(options) { }

        public DbSet<UserStore> UserStores { get; set; }
        public DbSet<UserStoreNotifiactions> UserStoreNotifiactions { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<FavoriteProduct> FavoriteProducts { get; set; }
        public DbSet<ComparedProduct> ComparedProducts { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Subcategory> Subcategories { get; set; }
        public DbSet<CarouselImage> CaroselImages { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<ProductAttibuteGroup> ProductAttibuteGroups { get; set; }
        public DbSet<ViewedProduct> ViewedProducts { get; set; }
        public DbSet<CartProduct> CartProducts { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyAllConfigurations();
            
        }
    }
}
