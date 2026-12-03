using Microsoft.AspNetCore.Authorization;
using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;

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
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<Sale>>> GetAll()
    {
        var message = string.Empty;
        try
        {
            var sales = await _saleRepository.GetAllAsync();
            return Ok(sales);
        }
        catch (Exception ex)
        {
            message = "There was an issue retrieving the sales. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Sale>> GetById(int id)
    {
        var message = string.Empty;
        try
        {
            var sale = await _saleRepository.GetByIdAsync(id);

            if (sale is null)
                return NotFound();

            return Ok(sale);
        }
        catch (Exception ex)
        {
            message = "There was an issue retrieving the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Create(Sale sale)
    {
        var message = string.Empty;
        try
        {
            if (sale is null)
                return BadRequest("Sale object is null");

            var pricingError = await ApplyPricingAsync(sale);
            if (pricingError is not null)
                return BadRequest(new { Message = pricingError });

            await _saleRepository.AddAsync(sale);

            _loggingService.LogInformation($"Sale alta efectuada: {JsonConvert.SerializeObject(sale)}");
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
        }
        catch (Exception ex)
        {
            message = "There was an issue creating the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }




    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] Sale sale)
    {
        var message = string.Empty;
        try
        {
            if (sale is null || id != sale.Id)
                return BadRequest();

            var pricingError = await ApplyPricingAsync(sale);
            if (pricingError is not null)
                return BadRequest(new { Message = pricingError });

            await _saleRepository.UpdateAsync(sale);

            _loggingService.LogInformation($"Sale actualización efectuada: {JsonConvert.SerializeObject(sale)}");
            return NoContent();
        }
        catch (Exception ex)
        {
            message = "There was an issue updating the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id)
    {
        var message = string.Empty;
        try
        {
            await _saleRepository.DeleteAsync(id);

            _loggingService.LogInformation($"Sale baja efectuada: {id}");
            return NoContent();
        }
        catch (Exception ex)
        {
            message = "There was an issue deleting the sale. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }


    // The amount is always calculated on the server (price x quantity); the client value is ignored
    private async Task<string> ApplyPricingAsync(Sale sale)
    {
        if (sale.Quantity <= 0)
            return "Quantity must be greater than zero.";

        var product = await _productRepository.GetByIdAsync(sale.IdProduct);
        if (product is null)
            return "The selected product does not exist.";

        sale.Amount = product.Price * sale.Quantity;
        return null;
    }
}
