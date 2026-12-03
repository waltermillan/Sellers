using Core.Entities;
using Core.Interfases;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class SalesProcessingService : ISalesProcessingService
{
    private readonly ApplicationDbContext _context;

    public SalesProcessingService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Copies every current sale to T_SALE_PROCESSED, registers a T_SALE_HISTORIC record and
    // deletes the original sales. Everything is saved with a single SaveChanges call, which
    // EF Core runs inside one database transaction: either all changes are applied or none.
    public async Task<int> ProcessAllAsync()
    {
        var sales = await _context.Sales.ToListAsync();

        if (sales.Count == 0)
            return 0;

        _context.SalesProcessed.AddRange(sales.Select(sale => new SaleProcessed
        {
            IdBuyer = sale.IdBuyer,
            IdSeller = sale.IdSeller,
            IdProduct = sale.IdProduct,
            Date = sale.Date,
            Amount = sale.Amount,
            Quantity = sale.Quantity
        }));

        _context.SalesHistoric.Add(new SaleHistoric
        {
            NumberOfSales = sales.Count,
            Status = "SUCCESS",
            ProcessedDate = DateTime.UtcNow
        });

        _context.Sales.RemoveRange(sales);

        await _context.SaveChangesAsync();

        return sales.Count;
    }
}
