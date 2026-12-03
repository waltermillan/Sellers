using Core.DTOs;
using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/salesprocessed")]
public class SaleProcessedController : ControllerBase
{
    private readonly ISaleProcessedRepository _saleProcessedRepository;
    private readonly ISaleRepository _saleRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IBuyerRepository _buyerRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILoggingService _loggingService;
    private readonly ISalesProcessingService _salesProcessingService;

    public SaleProcessedController(
        ISaleProcessedRepository saleProcessedRepository,
        ISaleRepository saleRepository,
        ISellerRepository sellerRepository,
        IBuyerRepository buyerRepository,
        IProductRepository productRepository,
        ILoggingService loggingService,
        ISalesProcessingService salesProcessingService)
    {
        _saleProcessedRepository = saleProcessedRepository;
        _saleRepository = saleRepository;
        _sellerRepository = sellerRepository;
        _buyerRepository = buyerRepository;
        _productRepository = productRepository;
        _loggingService = loggingService;
        _salesProcessingService = salesProcessingService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleProcessedDTO>>> GetAll()
    {
        try
        {
            var salesProcessed = await _saleProcessedRepository.GetAllAsync();

            // Load each lookup table once and join in memory (avoids one query per row)
            var sellers = (await _sellerRepository.GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);
            var buyers = (await _buyerRepository.GetAllAsync()).ToDictionary(b => b.Id, b => b.Name);
            var products = (await _productRepository.GetAllAsync()).ToDictionary(p => p.Id, p => p.Name);

            var result = salesProcessed.Select(s => new SaleProcessedDTO
            {
                Id = s.Id,
                IdSeller = s.IdSeller,
                SellerName = sellers.GetValueOrDefault(s.IdSeller),
                IdBuyer = s.IdBuyer,
                BuyerName = buyers.GetValueOrDefault(s.IdBuyer),
                IdProduct = s.IdProduct,
                ProductName = products.GetValueOrDefault(s.IdProduct),
                Quantity = s.Quantity,
                Amount = s.Amount,
                Date = s.Date
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the processed sales. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleProcessed>> GetById(int id)
    {
        try
        {
            var saleProcessed = await _saleProcessedRepository.GetByIdAsync(id);
            return saleProcessed is null ? NotFound() : Ok(saleProcessed);
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the processed sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    // Processes all pending sales in a single database transaction: copies them to processed sales,
    // registers the historic record and deletes the originals (all or nothing)
    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> ProcessAll()
    {
        try
        {
            var count = await _salesProcessingService.ProcessAllAsync();

            _loggingService.LogInformation($"Sales processed: {count} records.");
            return StatusCode(StatusCodes.Status201Created, new { Message = "Sales processed successfully.", Count = count });
        }
        catch (Exception ex)
        {
            const string message = "There was an issue processing the sales. No changes were saved.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }
}