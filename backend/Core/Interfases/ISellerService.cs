using Core.DTOs;

namespace Core.Interfases;

public interface ISellerService
{
    Task<IEnumerable<SellerResponse>> GetAllAsync();
    Task<(IEnumerable<SellerResponse> Items, int TotalCount)> GetPageAsync(int page, int pageSize);
    Task<SellerResponse> GetByIdAsync(int id);
    Task<SellerResponse> CreateAsync(SellerRequest request);
    Task UpdateAsync(int id, SellerRequest request);
    Task DeleteAsync(int id);
}