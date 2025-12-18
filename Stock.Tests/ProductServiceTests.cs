using Moq;
using Stock.Application.Services;
using Stock.Domain.Entities;
using Stock.Domain.Exceptions;
using Stock.Domain.Interfaces;
using Xunit;

namespace Stock.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repoMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repoMock = new Mock<IProductRepository>();
            _service = new ProductService(_repoMock.Object);
        }

        [Fact]
        public async Task Create_ReturnsId_WhenValid()
        {
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Product>())).ReturnsAsync(42);

            var id = await _service.CreateAsync("ProdA", 9.99m, 5);

            Assert.Equal(42, id);
            _repoMock.Verify(r => r.CreateAsync(It.Is<Product>(p =>
                p.Name == "ProdA" &&
                p.Price == 9.99m &&
                p.QuantityInStock == 5 
            )), Times.Once);
        }

        [Fact]
        public async Task Update_Throws_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);

            var ex = await Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateAsync(99, "Novo", 10m, 20));

            Assert.Contains("não encontrado", ex.Message);
        }

        [Fact]
        public async Task Update_CallsRepository_WhenValid()
        {
            var existing = new Product("Velho", 5m, 10);
            _repoMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(existing);

            await _service.UpdateAsync(7, "Novo Nome", 15.5m, 30);

            _repoMock.Verify(r => r.UpdateAsync(7, It.Is<Product>(p =>
                p.Name == "Novo Nome" &&
                p.Price == 15.5m &&
                p.QuantityInStock == 30 
            )), Times.Once);
        }
    }
}