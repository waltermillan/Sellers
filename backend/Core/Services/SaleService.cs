using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Interfases;

namespace Core.Services;

// Application logic for sales. The controller only translates HTTP requests into these calls.
public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILoggingService _loggingService;

    public SaleService(ISaleRepository saleRepository, IProductRepository productRepository, ILoggingService loggingService)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _loggingService = loggingService;
    }

    public async Task<IEnumerable<SaleResponse>> GetAllAsync()
    {
        var sales = await _saleRepository.GetAllAsync();
        return sales.Select(ToResponse);
    }

    public async Task<SaleResponse> GetByIdAsync(int id)
    {
        return ToResponse(await GetExistingAsync(id));
    }

    public async Task<SaleResponse> CreateAsync(SaleRequest request)
    {
        var sale = new Sale();
        Apply(request, sale);
        await ApplyPricingAsync(sale);

        await _saleRepository.AddAsync(sale);

        _loggingService.LogInformation($"Sale created: {sale.Id} (product {sale.IdProduct}, quantity {sale.Quantity}, amount {sale.Amount}).");
        return ToResponse(sale);
    }

    public async Task UpdateAsync(int id, SaleRequest request)
    {
        var sale = await GetExistingAsync(id);
        Apply(request, sale);
        await ApplyPricingAsync(sale);

        await _saleRepository.UpdateAsync(sale);

        _loggingService.LogInformation($"Sale updated: {sale.Id} (product {sale.IdProduct}, quantity {sale.Quantity}, amount {sale.Amount}).");
    }

    public async Task DeleteAsync(int id)
    {
        await GetExistingAsync(id);
        await _saleRepository.DeleteAsync(id);

        _loggingService.LogInformation($"Sale deleted: {id}.");
    }

    private async Task<Sale> GetExistingAsync(int id)
    {
        return await _saleRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Sale {id} not found.");
    }

    private static void Apply(SaleRequest request, Sale sale)
    {
        sale.IdBuyer = request.IdBuyer!.Value;
        sale.IdSeller = request.IdSeller!.Value;
        sale.IdProduct = request.IdProduct!.Value;
        sale.Date = request.Date!.Value;
        sale.Quantity = request.Quantity!.Value;
    }

    // The amount is always calculated here (price x quantity); clients cannot set it
    private async Task ApplyPricingAsync(Sale sale)
    {
        var product = await _productRepository.GetByIdAsync(sale.IdProduct)
            ?? throw new BusinessRuleException("The selected product does not exist.");

        sale.Amount = product.Price * sale.Quantity;
    }

    private static SaleResponse ToResponse(Sale sale) => new()
    {
        Id = sale.Id,
        IdBuyer = sale.IdBuyer,
        IdSeller = sale.IdSeller,
        IdProduct = sale.IdProduct,
        Date = sale.Date,
        Amount = sale.Amount,
        Quantity = sale.Quantity
    };
}
