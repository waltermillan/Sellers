using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class BuyerServiceTests
    {
        private readonly Mock<IBuyerRepository> _buyers = new();
        private readonly BuyerService _service;

        public BuyerServiceTests()
        {
            _service = new BuyerService(_buyers.Object, new Mock<ILoggingService>().Object);
        }

        [Fact]
        public async Task CreateAsync_StoresFullNumberButReturnsItMasked()
        {
            var result = await _service.CreateAsync(new CreateBuyerRequest { Name = " Ana Martínez ", SocialSecurityNumber = " 123456789 " });

            Assert.Equal("*****6789", result.SocialSecurityNumber);
            _buyers.Verify(r => r.AddAsync(It.Is<Buyer>(b => b.Name == "Ana Martínez" && b.SocialSecurityNumber == "123456789")), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithBlankNumber_StoresNull()
        {
            var result = await _service.CreateAsync(new CreateBuyerRequest { Name = "Ana", SocialSecurityNumber = "   " });

            Assert.Null(result.SocialSecurityNumber);
            _buyers.Verify(r => r.AddAsync(It.Is<Buyer>(b => b.SocialSecurityNumber == null)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithEmptyNumber_KeepsTheCurrentOne()
        {
            _buyers.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(new Buyer { Id = 4, Name = "Old", SocialSecurityNumber = "123456789" });

            await _service.UpdateAsync(4, new UpdateBuyerRequest { Name = "New name", SocialSecurityNumber = "" });

            _buyers.Verify(r => r.UpdateAsync(It.Is<Buyer>(b => b.Name == "New name" && b.SocialSecurityNumber == "123456789")), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithNewNumber_ReplacesIt()
        {
            _buyers.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(new Buyer { Id = 4, Name = "Old", SocialSecurityNumber = "123456789" });

            await _service.UpdateAsync(4, new UpdateBuyerRequest { Name = "Old", SocialSecurityNumber = "987654321" });

            _buyers.Verify(r => r.UpdateAsync(It.Is<Buyer>(b => b.SocialSecurityNumber == "987654321")), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithMissingBuyer_ThrowsNotFound()
        {
            _buyers.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Buyer)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(99, new UpdateBuyerRequest { Name = "X" }));
        }

        [Fact]
        public async Task DeleteAsync_ExistingBuyer_Deletes()
        {
            _buyers.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(new Buyer { Id = 4 });

            await _service.DeleteAsync(4);

            _buyers.Verify(r => r.DeleteAsync(4), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithMissingBuyer_ThrowsAndDoesNotDelete()
        {
            _buyers.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Buyer)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));

            _buyers.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_WithMissingBuyer_ThrowsNotFound()
        {
            _buyers.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Buyer)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));
        }

        [Theory]
        [InlineData("123456789", "*****6789")]
        [InlineData("1234", "****")]
        [InlineData("12", "**")]
        [InlineData("", "")]
        [InlineData(null, null)]
        public void Mask_KeepsOnlyTheLastFourCharacters(string value, string expected)
        {
            Assert.Equal(expected, BuyerService.Mask(value));
        }
    }
}