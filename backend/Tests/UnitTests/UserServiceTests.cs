using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Helpers;
using Core.Interfases;
using Core.Services;
using Moq;

namespace Tests.UnitTests
{
    public class UserServiceTests
    {
        private const string Password = "Demo1234";

        private readonly Mock<IUserRepository> _users = new();
        private readonly UserService _service;

        public UserServiceTests()
        {
            _service = new UserService(_users.Object, new Mock<ILoggingService>().Object);
        }

        private static User ExistingUser() => new()
        {
            Id = 2,
            UserName = "maria.lopez",
            PasswordHash = PasswordHasher.HashPassword(Password),
            Role = UserRoles.User
        };

        [Fact]
        public async Task AuthenticateAsync_WithValidCredentials_ReturnsTheUser()
        {
            _users.Setup(r => r.GetByUsrAsync("maria.lopez")).ReturnsAsync(ExistingUser());

            var user = await _service.AuthenticateAsync("maria.lopez", Password);

            Assert.NotNull(user);
            Assert.Equal(2, user.Id);
        }

        [Fact]
        public async Task AuthenticateAsync_WithWrongPassword_ReturnsNull()
        {
            _users.Setup(r => r.GetByUsrAsync("maria.lopez")).ReturnsAsync(ExistingUser());

            Assert.Null(await _service.AuthenticateAsync("maria.lopez", "wrong-password"));
        }

        [Fact]
        public async Task AuthenticateAsync_WithUnknownUser_ReturnsNull()
        {
            _users.Setup(r => r.GetByUsrAsync(It.IsAny<string>())).ReturnsAsync((User)null);

            Assert.Null(await _service.AuthenticateAsync("nobody", Password));
        }

        [Fact]
        public async Task CreateAsync_StoresAHashAndDefaultsToTheUserRole()
        {
            _users.Setup(r => r.GetByUsrAsync(It.IsAny<string>())).ReturnsAsync((User)null);

            var result = await _service.CreateAsync(new CreateUserRequest { UserName = "new.user", Password = Password });

            Assert.Equal(UserRoles.User, result.Role);
            _users.Verify(r => r.AddAsync(It.Is<User>(u =>
                u.UserName == "new.user" &&
                u.PasswordHash != Password &&
                PasswordHasher.VerifyPassword(Password, u.PasswordHash))), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithExistingUserName_ThrowsConflictAndDoesNotAdd()
        {
            _users.Setup(r => r.GetByUsrAsync("maria.lopez")).ReturnsAsync(ExistingUser());

            await Assert.ThrowsAsync<ConflictException>(() =>
                _service.CreateAsync(new CreateUserRequest { UserName = "maria.lopez", Password = Password }));

            _users.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_WithEmptyPassword_KeepsTheCurrentHash()
        {
            var user = ExistingUser();
            var currentHash = user.PasswordHash;
            _users.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(user);

            await _service.UpdateAsync(2, new UpdateUserRequest { UserName = "maria.lopez2", Password = "" });

            _users.Verify(r => r.UpdateAsync(It.Is<User>(u => u.UserName == "maria.lopez2" && u.PasswordHash == currentHash)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithNewPassword_ReplacesTheHash()
        {
            _users.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(ExistingUser());

            await _service.UpdateAsync(2, new UpdateUserRequest { UserName = "maria.lopez", Password = "NewPass123" });

            _users.Verify(r => r.UpdateAsync(It.Is<User>(u => PasswordHasher.VerifyPassword("NewPass123", u.PasswordHash))), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithMissingUser_ThrowsNotFound()
        {
            _users.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((User)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(99, new UpdateUserRequest { UserName = "x" }));
        }

        [Fact]
        public async Task DeleteAsync_ExistingUser_Deletes()
        {
            _users.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(ExistingUser());

            await _service.DeleteAsync(2);

            _users.Verify(r => r.DeleteAsync(2), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithMissingUser_ThrowsAndDoesNotDelete()
        {
            _users.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((User)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(99));

            _users.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_NeverReturnsThePasswordHash()
        {
            _users.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(ExistingUser());

            var result = await _service.GetByIdAsync(2);

            Assert.DoesNotContain(typeof(UserResponse).GetProperties(), p => p.Name.Contains("Password"));
            Assert.Equal("maria.lopez", result.UserName);
        }
    }
}
