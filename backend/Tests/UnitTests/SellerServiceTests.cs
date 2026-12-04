using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class SellerServiceTests
    {
        private readonly Mock<ISellerRepository> _sellers = new();
        private readonly SellerService _service;

        public SellerServiceTests()
        {
            _service = new SellerService(_sellers.Object, new Mock<ILoggingService>().Object);
        }

        private static SellerRequest Request(string name = "  Ana Gómez  ") => new()
        {
            Name = name,
            Birthday = new DateTime(1990, 7, 23)
        };

        [Fact]
        public async Task CreateAsync_TrimsNameAndSaves()
        {
            var result = await _service.CreateAsync(Request());

            Assert.Equal("Ana Gómez", result.Name);
            _sellers.Verify(r => r.AddAsync(It.Is<Seller>(s => s.Name == "Ana Gómez" && s.Birthday == new DateTime(1990, 7, 23))), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesNameAndBirthday()
        {
            _sellers.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new Seller { Id = 5, Name = "Old", Birthday = new DateTime(1980, 1, 1) });

            await _service.UpdateAsync(5, Request("New name"));

            _sellers.Verify(r => r.UpdateAsync(It.Is<Seller>(s => s.Id == 5 && s.Name == "New name" && s.Birthday == new DateTime(1990, 7, 23))), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithMissingSeller_ThrowsNotFound()
        {
            _sellers.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Seller)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(99, Request()));
        }

        [Fact]
        public async Task DeleteAsync_ExistingSeller_Deletes()
        {
            _sellers.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new Seller { Id = 5 });

            await _service.DeleteAsync(5);

            _sellers.Verify(r => r.DeleteAsync(5), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithMissingSeller_ThrowsAndDoesNotDelete()
        {
            _sellers.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Seller)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));

            _sellers.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_WithMissingSeller_ThrowsNotFound()
        {
            _sellers.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Seller)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }

        [Fact]
        public async Task GetPageAsync_ReturnsItemsAndTotal()
        {
            var page = new List<Seller> { new() { Id = 11, Name = "A" }, new() { Id = 12, Name = "B" } };
            _sellers.Setup(r => r.GetPageAsync(2, 10)).ReturnsAsync(((IEnumerable<Seller>)page, 57));

            var (items, totalCount) = await _service.GetPageAsync(2, 10);

            Assert.Equal(new[] { 11, 12 }, items.Select(s => s.Id));
            Assert.Equal(57, totalCount);
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 0)]
        [InlineData(1, 101)]
        public async Task GetPageAsync_WithInvalidParameters_Throws(int page, int pageSize)
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => _service.GetPageAsync(page, pageSize));

            _sellers.Verify(r => r.GetPageAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }
    }
}