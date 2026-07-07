using MediatR;
using SmallProudctManagment.Features.Proudct.Command;
using SmallProudctManagment.Models;
using SmallProudctManagment.Repository;

namespace SmallProudctManagment.Features.Proudct.Queries
{
    public class GetAllProductHandler(IProductRepository _proudctRepository) : IRequestHandler<GetAllProductQuery,List<ProductModel>>
    {
        public async Task<List<ProductModel>>Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            return await _proudctRepository.GetAllAsync();
        }
    }
}
