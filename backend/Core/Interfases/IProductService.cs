using Core.DTOs;

namespace Core.Interfases;

public interface IProductService
{
    Task<IEnumerable<ProductResponse>> GetAllAsync();
    Task<(IEnumerable<ProductResponse> Items, int TotalCount)> GetPageAsync(int page, int pageSize);
    Task<ProductResponse> GetByIdAsync(int id);
    Task<ProductResponse> CreateAsync(ProductRequest request);
    Task UpdateAsync(int id, ProductRequest request);
    Task DeleteAsync(int id);
}
