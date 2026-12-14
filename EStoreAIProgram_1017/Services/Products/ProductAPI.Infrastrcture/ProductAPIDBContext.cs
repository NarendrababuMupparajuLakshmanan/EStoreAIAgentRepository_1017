using Microsoft.EntityFrameworkCore;
using ProductAPI.Core.Models;

namespace ProductAPI.Infrastrcture
{
    public class ProductAPIDBContext : DbContext
    {

        public ProductAPIDBContext(DbContextOptions<ProductAPIDBContext> options)
            : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Create a table for ProductModel in the database
            modelBuilder.Entity<ProductModel>().ToTable("Products");

            //specify the primary key for the ProductModel table
            modelBuilder.Entity<ProductModel>().HasKey(p => p.Id);

            //specify the properties for the ProductModel table
            modelBuilder.Entity<ProductModel>().Property(p => p.ProductName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<ProductModel>().Property(p => p.ProductDescription).IsRequired().HasMaxLength(250);
            modelBuilder.Entity<ProductModel>().Property(p => p.BrandName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<ProductModel>().Property(p => p.CategoryName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<ProductModel>().Property(p => p.ImageName).HasMaxLength(250);
            modelBuilder.Entity<ProductModel>().Property(p => p.ImageUrl).HasMaxLength(500);
            modelBuilder.Entity<ProductModel>().Property(p => p.Price).HasColumnType("decimal(18,2)");
        }
    }
}
