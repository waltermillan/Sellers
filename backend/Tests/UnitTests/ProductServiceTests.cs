using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _products = new();
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _service = new ProductService(_products.Object, new Mock<ILoggingService>().Object);
        }

        private static ProductRequest Request(string name = "  Keyboard  ") => new()
        {
            Name = name,
            PackagingDate = new DateTime(2026, 2, 1),
            Stock = 30,
            Price = 49.90m
        };

        [Fact]
        public async Task CreateAsync_TrimsNameAndSavesAllFields()
        {
            var result = await _service.CreateAsync(Request());

            Assert.Equal("Keyboard", result.Name);
            _products.Verify(r => r.AddAsync(It.Is<Product>(p =>
                p.Name == "Keyboard" && p.Stock == 30 && p.Price == 49.90m && p.PackagingDate == new DateTime(2026, 2, 1))), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesAllFields()
        {
            _products.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Product { Id = 3, Name = "Old", Stock = 1, Price = 1m });

            await _service.UpdateAsync(3, Request("Mechanical keyboard"));

            _products.Verify(r => r.UpdateAsync(It.Is<Product>(p =>
                p.Id == 3 && p.Name == "Mechanical keyboard" && p.Stock == 30 && p.Price == 49.90m)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithMissingProduct_ThrowsNotFound()
        {
            _products.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(99, Request()));
        }

        [Fact]
        public async Task DeleteAsync_ExistingProduct_Deletes()
        {
            _products.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Product { Id = 3 });

            await _service.DeleteAsync(3);

            _products.Verify(r => r.DeleteAsync(3), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithMissingProduct_ThrowsAndDoesNotDelete()
        {
            _products.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));

            _products.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingProduct_ReturnsIt()
        {
            _products.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Product { Id = 3, Name = "Keyboard", Price = 49.90m });

            var result = await _service.GetByIdAsync(3);

            Assert.Equal("Keyboard", result.Name);
            Assert.Equal(49.90m, result.Price);
        }

        [Fact]
        public async Task GetByIdAsync_WithMissingProduct_ThrowsNotFound()
        {
            _products.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProducts()
        {
            _products.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product> { new() { Id = 1 }, new() { Id = 2 } });

            var result = await _service.GetAllAsync();

            Assert.Equal(new[] { 1, 2 }, result.Select(p => p.Id));
        }
    }
}