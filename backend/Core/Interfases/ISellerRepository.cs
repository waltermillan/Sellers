using Core.Entities;
using System.Net;

namespace Core.Interfases;

public interface ISellerRepository
{
    Task<Seller> GetByIdAsync(int id);
    Task<IEnumerable<Seller>> GetAllAsync();
    Task<(IEnumerable<Seller> Items, int TotalCount)> GetPageAsync(int page, int pageSize);
    Task AddAsync(Seller seller);
    Task UpdateAsync(Seller seller);
    Task DeleteAsync(int id);
}
