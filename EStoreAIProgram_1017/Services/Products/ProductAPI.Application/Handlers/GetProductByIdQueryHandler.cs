using MediatR;
using ProductAPI.Application.Mappers;
using ProductAPI.Application.Queries;
using ProductAPI.Core.DTOs;
using ProductAPI.Core.Models;
using ProductAPI.Core.Repository;

namespace ProductAPI.Application.Handlers
{
    public class GetProductByIdQueryHandler :
        IRequestHandler<GetProductByIdQuery, ProductDTO>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }
        public async Task<ProductDTO> Handle(GetProductByIdQuery request, 
            CancellationToken cancellationToken)
        {
            
            ProductModel productModel
                = await this._productRepository
                    .GetProductByIdAsync(request.Id, cancellationToken);

            return productModel.ToMapProductModel();
        }
    }
}
