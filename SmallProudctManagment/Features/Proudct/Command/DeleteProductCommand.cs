using MediatR;

namespace SmallProudctManagment.Features.Proudct.Command
{
    public record DeleteProductCommand(Guid Id):IRequest<bool>
    {
    }
}
