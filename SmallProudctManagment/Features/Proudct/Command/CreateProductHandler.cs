using MediatR;
using SmallProudctManagment.Models;
using SmallProudctManagment.Repository;

namespace SmallProudctManagment.Features.Proudct.Command
{
    public class CreateProductHandler(IProductRepository _proudctRepository) : IRequestHandler<CreateProductCommand, Guid>
    {
        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new ProductModel
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Price = request.Price

            };
            await _proudctRepository.AddAsync(product);
            return product.Id;
        }
    }
}
