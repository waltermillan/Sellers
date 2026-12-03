using Core.DTOs;
using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/sales")]
public class SaleController : ControllerBase
{
    private readonly ISaleRepository _saleRepository;
    private readonly ILoggingService _loggingService;
    private readonly IProductRepository _productRepository;

    public SaleController(ISaleRepository saleRepository, ILoggingService loggingService, IProductRepository productRepository)
    {
        _saleRepository = saleRepository;
        _loggingService = loggingService;
        _productRepository = productRepository;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleResponse>>> GetAll()
    {
        try
        {
            var sales = await _saleRepository.GetAllAsync();
            return Ok(sales.Select(ToResponse));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the sales. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleResponse>> GetById(int id)
    {
        try
        {
            var sale = await _saleRepository.GetByIdAsync(id);
            return sale is null ? NotFound() : Ok(ToResponse(sale));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleResponse>> Create([FromBody] SaleRequest request)
    {
        try
        {
            var sale = new Sale();
            Apply(request, sale);

            var pricingError = await ApplyPricingAsync(sale);
            if (pricingError is not null)
                return BadRequest(new { Message = pricingError });

            await _saleRepository.AddAsync(sale);

            _loggingService.LogInformation($"Sale created: {sale.Id} (product {sale.IdProduct}, quantity {sale.Quantity}, amount {sale.Amount}).");
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, ToResponse(sale));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue creating the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] SaleRequest request)
    {
        try
        {
            var sale = await _saleRepository.GetByIdAsync(id);
            if (sale is null)
                return NotFound();

            Apply(request, sale);

            var pricingError = await ApplyPricingAsync(sale);
            if (pricingError is not null)
                return BadRequest(new { Message = pricingError });

            await _saleRepository.UpdateAsync(sale);

            _loggingService.LogInformation($"Sale updated: {sale.Id} (product {sale.IdProduct}, quantity {sale.Quantity}, amount {sale.Amount}).");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue updating the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _saleRepository.DeleteAsync(id);
            _loggingService.LogInformation($"Sale deleted: {id}.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue deleting the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    private static void Apply(SaleRequest request, Sale sale)
    {
        sale.IdBuyer = request.IdBuyer!.Value;
        sale.IdSeller = request.IdSeller!.Value;
        sale.IdProduct = request.IdProduct!.Value;
        sale.Date = request.Date!.Value;
        sale.Quantity = request.Quantity!.Value;
    }

    // The amount is always calculated on the server (price x quantity)
    private async Task<string> ApplyPricingAsync(Sale sale)
    {
        var product = await _productRepository.GetByIdAsync(sale.IdProduct);
        if (product is null)
            return "The selected product does not exist.";

        sale.Amount = product.Price * sale.Quantity;
        return null;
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
