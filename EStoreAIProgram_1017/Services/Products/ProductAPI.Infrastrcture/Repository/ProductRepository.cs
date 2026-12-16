using Microsoft.EntityFrameworkCore;
using ProductAPI.Core.Models;
using ProductAPI.Core.Repository;

namespace ProductAPI.Infrastrcture.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductAPIDBContext _productAPIDBContext;

        public ProductRepository(ProductAPIDBContext productAPIDBContext)
        {
            this._productAPIDBContext = productAPIDBContext;
        }

        public async Task<bool> DeleteProductByIdAsync(ProductModel productModel, 
            CancellationToken cancellationToken)
        {
            this._productAPIDBContext.Products.Remove(productModel);
            await this._productAPIDBContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<ProductModel> GetProductByIdAsync(Guid Id,
            CancellationToken cancellationToken)
        {
            ProductModel? productModel
                = await this._productAPIDBContext.Products
                .FirstOrDefaultAsync(p => p.Id == Id, cancellationToken);

            if (productModel == null)
            {
                throw new Exception($"Product with Id {Id} not found.");
            }

            return productModel;
        }

        public async Task<List<ProductModel>> ListProductsAsync()
        {
            List<ProductModel> products
                = await this._productAPIDBContext.Products.ToListAsync();

            return products;
        }
    }
}
