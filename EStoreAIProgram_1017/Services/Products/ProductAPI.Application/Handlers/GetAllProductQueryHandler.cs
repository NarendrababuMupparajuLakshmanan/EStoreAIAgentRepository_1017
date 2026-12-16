using MediatR;
using ProductAPI.Application.Mappers;
using ProductAPI.Application.Queries;
using ProductAPI.Core.DTOs;
using ProductAPI.Core.Models;
using ProductAPI.Core.Repository;

namespace ProductAPI.Application.Handlers
{
    public class GetAllProductQueryHandler
        : IRequestHandler<GetAllProductQuery, List<ProductDTO>>
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductQueryHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<List<ProductDTO>> Handle(GetAllProductQuery request,
            CancellationToken cancellationToken)
        {
            List<ProductModel> productModels
                = await this._productRepository.ListProductsAsync();

            return productModels.ToMapProductModels();


        }
    }
}
