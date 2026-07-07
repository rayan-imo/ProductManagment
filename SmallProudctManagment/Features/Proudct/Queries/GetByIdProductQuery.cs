using MediatR;
using SmallProudctManagment.Models;
using SmallProudctManagment.Repository;

namespace SmallProudctManagment.Features.Proudct.Queries
{
    public record GetProductByIdQuery(Guid Id): IRequest<ProductModel>
    {
  
    }
}
