using MediatR;
using SmallProudctManagment.Models;
using SmallProudctManagment.Repository;

namespace SmallProudctManagment.Features.Proudct.Command
{
    public class DeleteProductHandler(IProductRepository _productRepository) : IRequestHandler<DeleteProductCommand, bool>
    {

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);

            if (product == null)
                return false;

            await _productRepository.DeleteAsync(request.Id);
            return true;
        }
    }
}

