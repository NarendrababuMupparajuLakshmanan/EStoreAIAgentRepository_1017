using ProductAPI.Core.Models;

namespace ProductAPI.Core.Repository
{
    public interface IProductRepository
    {
       Task<List<ProductModel>> ListProductsAsync();

        Task<ProductModel> GetProductByIdAsync(Guid Id,
            CancellationToken cancellationToken);

        Task<bool> DeleteProductByIdAsync(ProductModel productModel, 
            CancellationToken cancellationToken);
    }
}
