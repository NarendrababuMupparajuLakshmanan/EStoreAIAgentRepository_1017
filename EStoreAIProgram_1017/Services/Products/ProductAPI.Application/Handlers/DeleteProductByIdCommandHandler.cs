using MediatR;
using ProductAPI.Application.Commands;
using ProductAPI.Core.Models;
using ProductAPI.Core.Repository;

namespace ProductAPI.Application.Handlers
{
    public class DeleteProductByIdCommandHandler
        : IRequestHandler<DeleteProductByIdCommand, bool>
    {

        private readonly IProductRepository _productRepository;

        public DeleteProductByIdCommandHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<bool> Handle(DeleteProductByIdCommand request, 
            CancellationToken cancellationToken)
        {
            ProductModel? productModel
                = await this._productRepository
                    .GetProductByIdAsync(request.Id, cancellationToken);

            await this._productRepository.DeleteProductByIdAsync(productModel, 
                    cancellationToken);

            return true;
        }
    }
}
