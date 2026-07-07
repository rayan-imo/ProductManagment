using SmallProudctManagment.Models;

namespace SmallProudctManagment.Repository
{
    public interface IProductRepository
    {
        public Task<List<ProductModel>> GetAllAsync();
        public Task<ProductModel> GetByIdAsync(Guid Id);
        public Task AddAsync(ProductModel proudct);
        public Task UpdateAsync(ProductModel proudct);
        public Task DeleteAsync(Guid id);


    }
}
