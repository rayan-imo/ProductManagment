using SmallProudctManagment.Models;

namespace SmallProudctManagment.Repository
{
    public class ProudctRepository: IProductRepository
    { 
        private readonly List<ProductModel> _products=new List<ProductModel>();

        public Task<List<ProductModel>> GetAllAsync()
        {
            return Task.FromResult(_products);
        }

        public Task<ProductModel> GetByIdAsync(Guid id)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(product);
        }

        public Task AddAsync(ProductModel product)
        {
            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(ProductModel product)
        {
            var existing = _products.FirstOrDefault(x => x.Id == product.Id);

            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);

            if (product != null)
                _products.Remove(product);

            return Task.CompletedTask;
        }

      
    }
}

