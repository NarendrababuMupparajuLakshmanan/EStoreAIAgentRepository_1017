using MediatR;
using ProductAPI.Core.DTOs;

namespace ProductAPI.Application.Queries
{
    public record GetProductByIdQuery(Guid Id)
        : IRequest<ProductDTO>
    {

    }
}
