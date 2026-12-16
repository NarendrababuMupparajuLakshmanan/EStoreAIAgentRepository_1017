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

        /// <summary>
        /// All CRUD Operation should be performed in this Dbset Property
        /// </summary>
        public DbSet<ProductModel> Products { get; set; }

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
            modelBuilder.Entity<ProductModel>().Property(p => p.Quantity).IsRequired();

            modelBuilder.Entity<ProductModel>().HasData(
                new ProductModel
                {
                    Id = Guid.NewGuid(),
                    ProductName = "Product 1",
                    ProductDescription = "Description for Product 1",
                    BrandName = "Brand A",
                    CategoryName = "Category X",
                    ImageName = "product1.jpg",
                    ImageUrl = "https://example.com/images/product1.jpg",
                    Price = 30000,
                    Quantity = 50
                },
                new ProductModel
                {
                    Id = Guid.NewGuid(),
                    ProductName = "Product 2",
                    ProductDescription = "Description for Product 2",
                    BrandName = "Brand B",
                    CategoryName = "Category Y",
                    ImageName = "product2.jpg",
                    ImageUrl = "https://example.com/images/product2.jpg",
                    Price =50000,
                    Quantity = 30
                },
                new ProductModel
                {
                    Id = Guid.NewGuid(),
                    ProductName = "Product 3",
                    ProductDescription = "Description for Product 3",
                    BrandName = "Brand C",
                    CategoryName = "Category Z",
                    ImageName = "product3.jpg",
                    ImageUrl = "https://example.com/images/product3.jpg",
                    Price = 70000,
                    Quantity = 20
                }
            );
        }
    }
}
