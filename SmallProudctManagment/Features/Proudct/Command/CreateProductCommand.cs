using MediatR;

namespace SmallProudctManagment.Features.Proudct.Command
{
    public record CreateProductCommand(string Name,decimal Price):IRequest<Guid>
    {
    }
}
