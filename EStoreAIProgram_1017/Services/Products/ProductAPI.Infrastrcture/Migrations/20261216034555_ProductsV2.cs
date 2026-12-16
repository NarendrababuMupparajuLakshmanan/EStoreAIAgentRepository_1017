using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAPI.Infrastrcture.Migrations
{
    /// <inheritdoc />
    public partial class ProductsV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BrandName", "CategoryName", "ImageName", "ImageUrl", "Price", "ProductDescription", "ProductName" },
                values: new object[,]
                {
                    { new Guid("0352435e-92bd-4a06-b740-044c3b7d6495"), "Brand B", "Category Y", "product2.jpg", "https://example.com/images/product2.jpg", 50000m, "Description for Product 2", "Product 2" },
                    { new Guid("381d6101-a387-4332-9910-4f44dccbb86a"), "Brand C", "Category Z", "product3.jpg", "https://example.com/images/product3.jpg", 70000m, "Description for Product 3", "Product 3" },
                    { new Guid("bf197a67-8e81-4eec-a753-940ea0f04371"), "Brand A", "Category X", "product1.jpg", "https://example.com/images/product1.jpg", 30000m, "Description for Product 1", "Product 1" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("0352435e-92bd-4a06-b740-044c3b7d6495"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("381d6101-a387-4332-9910-4f44dccbb86a"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("bf197a67-8e81-4eec-a753-940ea0f04371"));
        }
    }
}
