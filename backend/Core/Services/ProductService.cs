using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Helpers;
using Core.Interfases;

namespace Core.Services;

// Application logic for products. The controller only translates HTTP requests into these calls.
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ILoggingService _loggingService;

    public ProductService(IProductRepository productRepository, ILoggingService loggingService)
    {
        _productRepository = productRepository;
        _loggingService = loggingService;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Select(ToResponse);
    }

    public async Task<(IEnumerable<ProductResponse> Items, int TotalCount)> GetPageAsync(int page, int pageSize)
    {
        Paging.Validate(page, pageSize);

        var (items, totalCount) = await _productRepository.GetPageAsync(page, pageSize);
        return (items.Select(ToResponse), totalCount);
    }

    public async Task<ProductResponse> GetByIdAsync(int id)
    {
        return ToResponse(await GetExistingAsync(id));
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest request)
    {
        var product = new Product();
        Apply(request, product);

        await _productRepository.AddAsync(product);

        _loggingService.LogInformation($"Product created: {product.Id} '{product.Name}'.");
        return ToResponse(product);
    }

    public async Task UpdateAsync(int id, ProductRequest request)
    {
        var product = await GetExistingAsync(id);
        Apply(request, product);

        await _productRepository.UpdateAsync(product);

        _loggingService.LogInformation($"Product updated: {product.Id} '{product.Name}'.");
    }

    public async Task DeleteAsync(int id)
    {
        await GetExistingAsync(id);
        await _productRepository.DeleteAsync(id);

        _loggingService.LogInformation($"Product deleted: {id}.");
    }

    private async Task<Product> GetExistingAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product {id} not found.");
    }

    private static void Apply(ProductRequest request, Product product)
    {
        product.Name = request.Name.Trim();
        product.PackagingDate = request.PackagingDate!.Value;
        product.Stock = request.Stock!.Value;
        product.Price = request.Price!.Value;
    }

    private static ProductResponse ToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        PackagingDate = product.PackagingDate,
        Stock = product.Stock,
        Price = product.Price
    };
}
