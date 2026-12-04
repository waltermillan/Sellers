using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class SaleServiceTests
    {
        private readonly Mock<ISaleRepository> _sales = new();
        private readonly Mock<IProductRepository> _products = new();
        private readonly SaleService _service;

        public SaleServiceTests()
        {
            _service = new SaleService(_sales.Object, _products.Object, new Mock<ILoggingService>().Object);
        }

        private static SaleRequest Request(int idProduct = 3, int quantity = 3) => new()
        {
            IdBuyer = 1,
            IdSeller = 2,
            IdProduct = idProduct,
            Date = new DateTime(2026, 12, 4),
            Quantity = quantity
        };

        [Fact]
        public async Task CreateAsync_CalculatesAmountFromProductPrice()
        {
            _products.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Product { Id = 3, Price = 49.90m });

            var result = await _service.CreateAsync(Request(quantity: 3));

            Assert.Equal(149.70m, result.Amount);
            _sales.Verify(r => r.AddAsync(It.Is<Sale>(s => s.Amount == 149.70m && s.Quantity == 3)), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithUnknownProduct_ThrowsAndDoesNotSave()
        {
            _products.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product)null);

            await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(Request()));

            _sales.Verify(r => r.AddAsync(It.IsAny<Sale>()), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_RecalculatesAmount()
        {
            var sale = new Sale { Id = 10, IdProduct = 3, Quantity = 1, Amount = 49.90m };
            _sales.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(sale);
            _products.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Product { Id = 3, Price = 49.90m });

            await _service.UpdateAsync(10, Request(quantity: 2));

            _sales.Verify(r => r.UpdateAsync(It.Is<Sale>(s => s.Id == 10 && s.Quantity == 2 && s.Amount == 99.80m)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithMissingSale_ThrowsNotFound()
        {
            _sales.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Sale)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(99, Request()));
        }

        [Fact]
        public async Task DeleteAsync_ExistingSale_Deletes()
        {
            _sales.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(new Sale { Id = 10 });

            await _service.DeleteAsync(10);

            _sales.Verify(r => r.DeleteAsync(10), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithMissingSale_ThrowsAndDoesNotDelete()
        {
            _sales.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Sale)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));

            _sales.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingSale_ReturnsIt()
        {
            _sales.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(new Sale { Id = 10, IdProduct = 3, Quantity = 2, Amount = 99.80m });

            var result = await _service.GetByIdAsync(10);

            Assert.Equal(10, result.Id);
            Assert.Equal(99.80m, result.Amount);
        }

        [Fact]
        public async Task GetByIdAsync_WithMissingSale_ThrowsNotFound()
        {
            _sales.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Sale)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }
    }
}
