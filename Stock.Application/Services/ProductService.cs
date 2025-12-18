using Stock.Application.Interfaces;
using Stock.Domain.Entities;
using Stock.Domain.Interfaces;

namespace Stock.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(string name, decimal price, int quantity)
        {
            var product = new Product(name, price, quantity);
            var createdId = await _repository.CreateAsync(product);
            return createdId;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<Product?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task UpdateAsync(int id, string name, decimal price, int quantity)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Produto não encontrado.");

            existing.Update(
                name,
                price,
                quantity
            );

            await _repository.UpdateAsync(id, existing);
        }

        public async Task DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}
