using Core.Entities;
using Core.Exceptions;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class SaleDTOServiceTests
    {
        private readonly Mock<ISaleRepository> _sales = new();
        private readonly Mock<IBuyerRepository> _buyers = new();
        private readonly Mock<ISellerRepository> _sellers = new();
        private readonly Mock<IProductRepository> _products = new();
        private readonly SaleDTOService _service;

        public SaleDTOServiceTests()
        {
            _service = new SaleDTOService(_sales.Object, _buyers.Object, _sellers.Object, _products.Object);

            _buyers.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Buyer { Id = 1, Name = "Ana" } });
            _sellers.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Seller { Id = 2, Name = "Luis" } });
            _products.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Product { Id = 3, Name = "Laptop" } });
        }

        private static Sale NewSale(int id, int buyer = 1, int seller = 2, int product = 3) => new()
        {
            Id = id, IdBuyer = buyer, IdSeller = seller, IdProduct = product, Quantity = 2, Amount = 20m, Date = new DateTime(2026, 12, 1)
        };

        [Fact]
        public async Task GetAllAsync_AddsTheNamesOfSellerBuyerAndProduct()
        {
            _sales.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { NewSale(10) });

            var sale = Assert.Single(await _service.GetAllAsync());

            Assert.Equal("Luis", sale.SellerName);
            Assert.Equal("Ana", sale.BuyerName);
            Assert.Equal("Laptop", sale.ProductName);
            Assert.Equal(20m, sale.Amount);
        }

        [Fact]
        public async Task GetAllAsync_LoadsEachRelatedTableOnlyOnce()
        {
            _sales.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { NewSale(10), NewSale(11), NewSale(12) });

            var result = await _service.GetAllAsync();

            Assert.Equal(3, result.Count());
            _buyers.Verify(r => r.GetAllAsync(), Times.Once);
            _sellers.Verify(r => r.GetAllAsync(), Times.Once);
            _products.Verify(r => r.GetAllAsync(), Times.Once);
            _buyers.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetAllAsync_SkipsSalesWithMissingReferences()
        {
            _sales.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { NewSale(10), NewSale(11, buyer: 99) });

            var sale = Assert.Single(await _service.GetAllAsync());

            Assert.Equal(10, sale.Id);
        }

        [Fact]
        public async Task GetAllAsync_WithNoSales_ReturnsEmptyWithoutLoadingOtherTables()
        {
            _sales.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Sale>());

            Assert.Empty(await _service.GetAllAsync());
            _buyers.Verify(r => r.GetAllAsync(), Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTheSaleWithNames()
        {
            _sales.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(NewSale(10));
            _buyers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Buyer { Id = 1, Name = "Ana" });
            _sellers.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Seller { Id = 2, Name = "Luis" });
            _products.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Product { Id = 3, Name = "Laptop" });

            var sale = await _service.GetByIdAsync(10);

            Assert.Equal("Luis", sale.SellerName);
            Assert.Equal("Laptop", sale.ProductName);
        }

        [Fact]
        public async Task GetByIdAsync_WithMissingSale_ThrowsNotFound()
        {
            _sales.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Sale)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }
    }
}
