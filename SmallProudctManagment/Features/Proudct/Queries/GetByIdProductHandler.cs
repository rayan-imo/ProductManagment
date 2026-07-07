using MediatR;
using SmallProudctManagment.Models;
using SmallProudctManagment.Repository;

namespace SmallProudctManagment.Features.Proudct.Queries
{
    public class GetProductByIdHandler(IProductRepository _productRepository) : IRequestHandler<GetProductByIdQuery, ProductModel>
    {
        public async Task<ProductModel> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _productRepository.GetByIdAsync(request.Id);
        }
    }
}
