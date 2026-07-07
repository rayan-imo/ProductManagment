using MediatR;
using SmallProudctManagment.Models;

namespace SmallProudctManagment.Features.Proudct.Command
{
    public record UpdateProductCommand(Guid Id,string Name, decimal Price):IRequest<ProductModel>
    {
    }
}
