using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Helpers;
using Core.Interfases;

namespace Core.Services;

// Application logic for buyers. The social security number is stored in full,
// but it is only returned masked and it is never written to the logs.
public class BuyerService : IBuyerService
{
    private readonly IBuyerRepository _buyerRepository;
    private readonly ILoggingService _loggingService;

    public BuyerService(IBuyerRepository buyerRepository, ILoggingService loggingService)
    {
        _buyerRepository = buyerRepository;
        _loggingService = loggingService;
    }

    public async Task<IEnumerable<BuyerResponse>> GetAllAsync()
    {
        var buyers = await _buyerRepository.GetAllAsync();
        return buyers.Select(ToResponse);
    }

    public async Task<(IEnumerable<BuyerResponse> Items, int TotalCount)> GetPageAsync(int page, int pageSize)
    {
        Paging.Validate(page, pageSize);

        var (items, totalCount) = await _buyerRepository.GetPageAsync(page, pageSize);
        return (items.Select(ToResponse), totalCount);
    }

    public async Task<BuyerResponse> GetByIdAsync(int id)
    {
        return ToResponse(await GetExistingAsync(id));
    }

    public async Task<BuyerResponse> CreateAsync(CreateBuyerRequest request)
    {
        var buyer = new Buyer
        {
            Name = request.Name.Trim(),
            SocialSecurityNumber = Normalize(request.SocialSecurityNumber)
        };

        await _buyerRepository.AddAsync(buyer);

        _loggingService.LogInformation($"Buyer created: {buyer.Id} '{buyer.Name}'.");
        return ToResponse(buyer);
    }

    public async Task UpdateAsync(int id, UpdateBuyerRequest request)
    {
        var buyer = await GetExistingAsync(id);

        buyer.Name = request.Name.Trim();

        // An empty number means "keep the current one"
        var socialSecurityNumber = Normalize(request.SocialSecurityNumber);
        if (socialSecurityNumber is not null)
            buyer.SocialSecurityNumber = socialSecurityNumber;

        await _buyerRepository.UpdateAsync(buyer);

        _loggingService.LogInformation($"Buyer updated: {buyer.Id} '{buyer.Name}'.");
    }

    public async Task DeleteAsync(int id)
    {
        await GetExistingAsync(id);
        await _buyerRepository.DeleteAsync(id);

        _loggingService.LogInformation($"Buyer deleted: {id}.");
    }

    private async Task<Buyer> GetExistingAsync(int id)
    {
        return await _buyerRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Buyer {id} not found.");
    }

    private static string Normalize(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static BuyerResponse ToResponse(Buyer buyer) => new()
    {
        Id = buyer.Id,
        Name = buyer.Name,
        SocialSecurityNumber = Mask(buyer.SocialSecurityNumber)
    };

    // Keeps only the last 4 characters visible: "123456789" -> "*****6789"
    public static string Mask(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value.Length <= 4
            ? new string('*', value.Length)
            : new string('*', value.Length - 4) + value[^4..];
    }
}
