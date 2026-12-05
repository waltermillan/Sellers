using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Core.DTOs;
using Core.Entities;
using Core.Helpers;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.IntegrationTests
{
    // Runs the real API in memory, replacing Oracle with an in-memory database
    public class SellersApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = "SellersTests-" + Guid.NewGuid();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Jwt:Key", Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)));

            builder.ConfigureServices(services =>
            {
                var oracleRegistrations = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
                             || (d.ServiceType.IsGenericType
                                 && d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration")
                                 && d.ServiceType.GenericTypeArguments[0] == typeof(ApplicationDbContext)))
                    .ToList();

                foreach (var registration in oracleRegistrations)
                    services.Remove(registration);

                services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(_databaseName));
            });
        }
    }

    public class ApiTests : IClassFixture<SellersApiFactory>
    {
        private const string Password = "Test1234";
        private readonly SellersApiFactory _factory;

        public ApiTests(SellersApiFactory factory)
        {
            _factory = factory;

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (db.Users.Any())
                return;

            var now = DateTime.UtcNow;
            db.Users.Add(new User { UserName = "admin.test", PasswordHash = PasswordHasher.HashPassword(Password), Role = UserRoles.Admin, CreatedAt = now, UpdatedAt = now });
            db.Users.Add(new User { UserName = "user.test", PasswordHash = PasswordHasher.HashPassword(Password), Role = UserRoles.User, CreatedAt = now, UpdatedAt = now });
            for (var i = 1; i <= 25; i++)
                db.Sellers.Add(new Seller { Name = $"Seller {i}", Birthday = new DateTime(1980, 1, 1) });
            db.SaveChanges();
        }

        private async Task<HttpClient> CreateClientAsync(string userName = null)
        {
            var client = _factory.CreateClient();
            if (userName is null)
                return client;

            var response = await client.PostAsJsonAsync("/api/users/login", new { userName, password = Password });
            response.EnsureSuccessStatusCode();
            var login = await response.Content.ReadFromJsonAsync<LoginResult>();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
            return client;
        }

        private sealed class LoginResult
        {
            public string Token { get; set; }
            public string Role { get; set; }
        }

        [Fact]
        public async Task GetSellers_WithoutToken_Returns401()
        {
            var client = await CreateClientAsync();

            var response = await client.GetAsync("/api/sellers");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithWrongPassword_Returns401()
        {
            var client = await CreateClientAsync();

            var response = await client.PostAsJsonAsync("/api/users/login", new { userName = "admin.test", password = "wrong" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_ReturnsTokenAndRole()
        {
            var client = await CreateClientAsync();

            var response = await client.PostAsJsonAsync("/api/users/login", new { userName = "admin.test", password = Password });
            var login = await response.Content.ReadFromJsonAsync<LoginResult>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(string.IsNullOrEmpty(login.Token));
            Assert.Equal(UserRoles.Admin, login.Role);
        }

        [Fact]
        public async Task CreateUser_AsNonAdmin_Returns403()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.PostAsJsonAsync("/api/users", new { userName = "new.user1", password = Password });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreateUser_AsAdmin_Returns201()
        {
            var client = await CreateClientAsync("admin.test");

            var response = await client.PostAsJsonAsync("/api/users", new { userName = "new.user2", password = Password });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateUser_WithExistingUserName_Returns409()
        {
            var client = await CreateClientAsync("admin.test");

            var response = await client.PostAsJsonAsync("/api/users", new { userName = "user.test", password = Password });
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Contains("User 'user.test' already exists.", body);
        }
        [Fact]
        public async Task GetSaleDto_ThatDoesNotExist_Returns404()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.GetAsync("/api/sales/999999/dto");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
        [Fact]
        public async Task Health_WithoutToken_ReportsHealthyDatabase()
        {
            var client = await CreateClientAsync();

            var response = await client.GetAsync("/health");
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("\"status\":\"Healthy\"", body);
            Assert.Contains("\"name\":\"database\"", body);
        }

        [Fact]
        public async Task GetProducts_WithPaging_ReturnsTotalCountHeader()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.GetAsync("/api/products?page=1&pageSize=5");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.Contains("X-Total-Count"));
        }

        [Fact]
        public async Task GetSalesDto_WithInvalidPage_Returns400()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.GetAsync("/api/sales/dto?page=0&pageSize=10");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        [Fact]
        public async Task CreateSeller_Underage_Returns400WithReason()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.PostAsJsonAsync("/api/sellers", new { name = "Too Young", birthday = DateTime.Today.AddYears(-10) });
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("The age must be between 18 and 100 years.", body);
        }

        [Fact]
        public async Task UpdateSeller_ThatDoesNotExist_Returns404()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.PutAsJsonAsync("/api/sellers/999999", new { name = "Nobody", birthday = new DateTime(1990, 1, 1) });

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetSellers_WithPaging_ReturnsPageAndTotalCount()
        {
            var client = await CreateClientAsync("user.test");

            var response = await client.GetAsync("/api/sellers?page=2&pageSize=10");
            var sellers = await response.Content.ReadFromJsonAsync<List<SellerResponse>>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(10, sellers.Count);
            Assert.True(int.Parse(response.Headers.GetValues("X-Total-Count").First()) >= 25);
        }
    }
}
