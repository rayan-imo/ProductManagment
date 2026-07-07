using MediatR;
using SmallProudctManagment.Models;
using SmallProudctManagment.Repository;

namespace SmallProudctManagment.Features.Proudct.Command
{
    public class UpdateProductHandler(IProductRepository _productRepository) : IRequestHandler<UpdateProductCommand,ProductModel>
    {
        public async Task<ProductModel> Handle(UpdateProductCommand requeset, CancellationToken cancellationToken)

        {
           var product= new ProductModel
            {

                Id = requeset.Id,
                Name = requeset.Name,
                Price = requeset.Price,
            };
            await _productRepository.UpdateAsync(product);
            return await _productRepository.GetByIdAsync(product.Id);
        }
    }
}
