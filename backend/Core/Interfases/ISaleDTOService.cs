using Core.DTOs;

namespace Core.Interfases;

// Read model for the sales screen: each sale with its seller, buyer and product names
public interface ISaleDTOService
{
    Task<IEnumerable<SaleDTO>> GetAllAsync();
    Task<(IEnumerable<SaleDTO> Items, int TotalCount)> GetPageAsync(int page, int pageSize);
    Task<SaleDTO> GetByIdAsync(int id);
}
