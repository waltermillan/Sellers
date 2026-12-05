using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Helpers;
using Core.Interfases;

namespace Core.Services;

// Builds the sales list shown in the UI. Related tables are loaded once
// and joined in memory, instead of three queries per sale (N+1).
public class SaleDTOService : ISaleDTOService
{
    private readonly ISaleRepository _saleRepository;
    private readonly IBuyerRepository _buyerRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IProductRepository _productRepository;

    public SaleDTOService(ISaleRepository saleRepository,
                          IBuyerRepository buyerRepository,
                          ISellerRepository sellerRepository,
                          IProductRepository productRepository)
    {
        _saleRepository = saleRepository;
        _buyerRepository = buyerRepository;
        _sellerRepository = sellerRepository;
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<SaleDTO>> GetAllAsync()
    {
        return await WithNamesAsync(await _saleRepository.GetAllAsync());
    }

    public async Task<(IEnumerable<SaleDTO> Items, int TotalCount)> GetPageAsync(int page, int pageSize)
    {
        Paging.Validate(page, pageSize);

        var (sales, totalCount) = await _saleRepository.GetPageAsync(page, pageSize);
        return (await WithNamesAsync(sales), totalCount);
    }

    private async Task<IEnumerable<SaleDTO>> WithNamesAsync(IEnumerable<Sale> saleList)
    {
        var sales = saleList.ToList();
        if (sales.Count == 0)
            return Enumerable.Empty<SaleDTO>();

        var buyers = (await _buyerRepository.GetAllAsync()).ToDictionary(b => b.Id);
        var sellers = (await _sellerRepository.GetAllAsync()).ToDictionary(s => s.Id);
        var products = (await _productRepository.GetAllAsync()).ToDictionary(p => p.Id);

        var result = new List<SaleDTO>();
        foreach (var sale in sales)
        {
            // Foreign keys keep the data consistent; skip a sale if anything is missing anyway
            if (buyers.TryGetValue(sale.IdBuyer, out var buyer) &&
                sellers.TryGetValue(sale.IdSeller, out var seller) &&
                products.TryGetValue(sale.IdProduct, out var product))
            {
                result.Add(ToDto(sale, seller, buyer, product));
            }
        }

        return result;
    }

    public async Task<SaleDTO> GetByIdAsync(int id)
    {
        var sale = await _saleRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Sale {id} not found.");

        var buyer = await _buyerRepository.GetByIdAsync(sale.IdBuyer);
        var seller = await _sellerRepository.GetByIdAsync(sale.IdSeller);
        var product = await _productRepository.GetByIdAsync(sale.IdProduct);

        if (buyer is null || seller is null || product is null)
            throw new NotFoundException($"Sale {id} references a record that no longer exists.");

        return ToDto(sale, seller, buyer, product);
    }

    private static SaleDTO ToDto(Sale sale, Seller seller, Buyer buyer, Product product) => new()
    {
        Id = sale.Id,
        IdSeller = seller.Id,
        SellerName = seller.Name,
        IdBuyer = buyer.Id,
        BuyerName = buyer.Name,
        IdProduct = product.Id,
        ProductName = product.Name,
        Quantity = sale.Quantity,
        Amount = sale.Amount,
        Date = sale.Date
    };
}
