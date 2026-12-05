using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Helpers;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class PagingTests
    {
        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 0)]
        [InlineData(1, 101)]
        public void Validate_RejectsInvalidPageOrSize(int page, int pageSize)
        {
            Assert.Throws<BusinessRuleException>(() => Paging.Validate(page, pageSize));
        }

        [Fact]
        public void Validate_AcceptsTheMaximumPageSize()
        {
            Paging.Validate(1, Paging.MaxPageSize);
        }

        [Fact]
        public async Task ProductService_GetPageAsync_ReturnsItemsAndTotal()
        {
            var products = new Mock<IProductRepository>();
            products.Setup(r => r.GetPageAsync(2, 5))
                .ReturnsAsync(((IEnumerable<Product>)new[] { new Product { Id = 6, Name = "Mouse" } }, 12));
            var service = new ProductService(products.Object, new Mock<ILoggingService>().Object);

            var (items, totalCount) = await service.GetPageAsync(2, 5);

            Assert.Equal("Mouse", Assert.Single(items).Name);
            Assert.Equal(12, totalCount);
        }

        [Fact]
        public async Task ProductService_GetPageAsync_WithInvalidPage_DoesNotQuery()
        {
            var products = new Mock<IProductRepository>();
            var service = new ProductService(products.Object, new Mock<ILoggingService>().Object);

            await Assert.ThrowsAsync<BusinessRuleException>(() => service.GetPageAsync(0, 5));

            products.Verify(r => r.GetPageAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task BuyerService_GetPageAsync_KeepsNumbersMasked()
        {
            var buyers = new Mock<IBuyerRepository>();
            buyers.Setup(r => r.GetPageAsync(1, 10))
                .ReturnsAsync(((IEnumerable<Buyer>)new[] { new Buyer { Id = 1, Name = "Ana", SocialSecurityNumber = "123456789" } }, 1));
            var service = new BuyerService(buyers.Object, new Mock<ILoggingService>().Object);

            var (items, _) = await service.GetPageAsync(1, 10);

            Assert.Equal("*****6789", Assert.Single(items).SocialSecurityNumber);
        }

        [Fact]
        public async Task SaleDTOService_GetPageAsync_AddsNamesAndTotal()
        {
            var sales = new Mock<ISaleRepository>();
            var buyers = new Mock<IBuyerRepository>();
            var sellers = new Mock<ISellerRepository>();
            var products = new Mock<IProductRepository>();
            sales.Setup(r => r.GetPageAsync(1, 10))
                .ReturnsAsync(((IEnumerable<Sale>)new[] { new Sale { Id = 7, IdBuyer = 1, IdSeller = 2, IdProduct = 3, Quantity = 1, Amount = 10m } }, 25));
            buyers.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Buyer { Id = 1, Name = "Ana" } });
            sellers.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Seller { Id = 2, Name = "Luis" } });
            products.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Product { Id = 3, Name = "Laptop" } });
            var service = new SaleDTOService(sales.Object, buyers.Object, sellers.Object, products.Object);

            var (items, totalCount) = await service.GetPageAsync(1, 10);

            var sale = Assert.Single(items);
            Assert.Equal("Luis", sale.SellerName);
            Assert.Equal("Laptop", sale.ProductName);
            Assert.Equal(25, totalCount);
        }
    }
}
