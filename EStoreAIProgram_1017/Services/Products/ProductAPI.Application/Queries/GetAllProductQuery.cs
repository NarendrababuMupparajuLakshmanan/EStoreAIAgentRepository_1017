using MediatR;
using ProductAPI.Core.DTOs;

namespace ProductAPI.Application.Queries
{
    /// <summary>
    /// To make tihs class as a Query, we need to install MediatR Package
    /// </summary>
    public class GetAllProductQuery
        : IRequest<List<ProductDTO>>
    {
    }
}
