using MediatR;
using SmallProudctManagment.Models;

namespace SmallProudctManagment.Features.Proudct.Queries
{
    public record GetAllProductQuery():IRequest<List<ProductModel>>
    {
    }
}
