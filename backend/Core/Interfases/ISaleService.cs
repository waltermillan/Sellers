using Core.DTOs;

namespace Core.Interfases;

public interface ISaleService
{
    Task<IEnumerable<SaleResponse>> GetAllAsync();
    Task<SaleResponse> GetByIdAsync(int id);
    Task<SaleResponse> CreateAsync(SaleRequest request);
    Task UpdateAsync(int id, SaleRequest request);
    Task DeleteAsync(int id);
}
