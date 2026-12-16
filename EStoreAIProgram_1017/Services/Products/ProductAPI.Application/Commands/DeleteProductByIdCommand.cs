using MediatR;

namespace ProductAPI.Application.Commands
{
    public record DeleteProductByIdCommand(Guid Id)
        : IRequest<bool>
    {
    }
}
