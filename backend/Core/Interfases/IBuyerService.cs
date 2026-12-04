using Core.DTOs;

namespace Core.Interfases;

public interface IBuyerService
{
    Task<IEnumerable<BuyerResponse>> GetAllAsync();
    Task<BuyerResponse> GetByIdAsync(int id);
    Task<BuyerResponse> CreateAsync(CreateBuyerRequest request);
    Task UpdateAsync(int id, UpdateBuyerRequest request);
    Task DeleteAsync(int id);
}