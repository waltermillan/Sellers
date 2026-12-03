using Core.DTOs;
using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly ILoggingService _loggingService;

    public ProductController(IProductRepository productRepository, ILoggingService loggingService)
    {
        _productRepository = productRepository;
        _loggingService = loggingService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll()
    {
        try
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products.Select(ToResponse));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the products. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product is null ? NotFound() : Ok(ToResponse(product));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the product. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] ProductRequest request)
    {
        try
        {
            var product = new Product
            {
                Name = request.Name.Trim(),
                PackagingDate = request.PackagingDate!.Value,
                Stock = request.Stock!.Value,
                Price = request.Price!.Value
            };

            await _productRepository.AddAsync(product);

            _loggingService.LogInformation($"Product created: {product.Id} '{product.Name}'.");
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToResponse(product));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue creating the product. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] ProductRequest request)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            product.Name = request.Name.Trim();
            product.PackagingDate = request.PackagingDate!.Value;
            product.Stock = request.Stock!.Value;
            product.Price = request.Price!.Value;

            await _productRepository.UpdateAsync(product);

            _loggingService.LogInformation($"Product updated: {product.Id} '{product.Name}'.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue updating the product. Please try again later.";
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
            await _productRepository.DeleteAsync(id);
            _loggingService.LogInformation($"Product deleted: {id}.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue deleting the product. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    private static ProductResponse ToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        PackagingDate = product.PackagingDate,
        Stock = product.Stock,
        Price = product.Price
    };
}
