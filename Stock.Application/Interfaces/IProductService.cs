using Stock.Domain.Entities;

namespace Stock.Application.Interfaces
{
    public interface IProductService
    {
        Task<int> CreateAsync(string name, decimal price, int quantity);
        Task UpdateAsync(int id, string name, decimal price, int quantity);
        Task DeleteAsync(int id);
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
    }
}
