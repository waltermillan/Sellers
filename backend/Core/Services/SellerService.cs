using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Interfases;

namespace Core.Services;

// Application logic for sellers. The controller only translates HTTP requests into these calls.
public class SellerService : ISellerService
{
    public const int MaxPageSize = 100;

    private readonly ISellerRepository _sellerRepository;
    private readonly ILoggingService _loggingService;

    public SellerService(ISellerRepository sellerRepository, ILoggingService loggingService)
    {
        _sellerRepository = sellerRepository;
        _loggingService = loggingService;
    }

    public async Task<IEnumerable<SellerResponse>> GetAllAsync()
    {
        var sellers = await _sellerRepository.GetAllAsync();
        return sellers.Select(ToResponse);
    }

    public async Task<(IEnumerable<SellerResponse> Items, int TotalCount)> GetPageAsync(int page, int pageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            throw new BusinessRuleException($"page must be 1 or greater and pageSize between 1 and {MaxPageSize}.");

        var (items, totalCount) = await _sellerRepository.GetPageAsync(page, pageSize);
        return (items.Select(ToResponse), totalCount);
    }

    public async Task<SellerResponse> GetByIdAsync(int id)
    {
        return ToResponse(await GetExistingAsync(id));
    }

    public async Task<SellerResponse> CreateAsync(SellerRequest request)
    {
        var seller = new Seller();
        Apply(request, seller);

        await _sellerRepository.AddAsync(seller);

        _loggingService.LogInformation($"Seller created: {seller.Id} '{seller.Name}'.");
        return ToResponse(seller);
    }

    public async Task UpdateAsync(int id, SellerRequest request)
    {
        var seller = await GetExistingAsync(id);
        Apply(request, seller);

        await _sellerRepository.UpdateAsync(seller);

        _loggingService.LogInformation($"Seller updated: {seller.Id} '{seller.Name}'.");
    }

    public async Task DeleteAsync(int id)
    {
        await GetExistingAsync(id);
        await _sellerRepository.DeleteAsync(id);

        _loggingService.LogInformation($"Seller deleted: {id}.");
    }

    private async Task<Seller> GetExistingAsync(int id)
    {
        return await _sellerRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Seller {id} not found.");
    }

    private static void Apply(SellerRequest request, Seller seller)
    {
        seller.Name = request.Name.Trim();
        seller.Birthday = request.Birthday!.Value;
    }

    private static SellerResponse ToResponse(Seller seller) => new()
    {
        Id = seller.Id,
        Name = seller.Name,
        Birthday = seller.Birthday
    };
}