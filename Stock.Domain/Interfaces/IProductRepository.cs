using Stock.Domain.Entities;

namespace Stock.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<int> CreateAsync(Product product);
        Task UpdateAsync(int id, Product product);
        Task DeleteAsync(int id);
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
    }
}
