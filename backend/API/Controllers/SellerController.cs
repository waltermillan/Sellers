using Core.DTOs;
using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/sellers")]
public class SellerController : ControllerBase
{
    private readonly ISellerRepository _sellerRepository;
    private readonly ILoggingService _loggingService;

    public SellerController(ISellerRepository sellerRepository, ILoggingService loggingService)
    {
        _sellerRepository = sellerRepository;
        _loggingService = loggingService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SellerResponse>>> GetAll()
    {
        try
        {
            var sellers = await _sellerRepository.GetAllAsync();
            return Ok(sellers.Select(ToResponse));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the sellers. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SellerResponse>> GetById(int id)
    {
        try
        {
            var seller = await _sellerRepository.GetByIdAsync(id);
            return seller is null ? NotFound() : Ok(ToResponse(seller));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the seller. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SellerResponse>> Create([FromBody] SellerRequest request)
    {
        try
        {
            var seller = new Seller
            {
                Name = request.Name.Trim(),
                Birthday = request.Birthday!.Value
            };

            await _sellerRepository.AddAsync(seller);

            _loggingService.LogInformation($"Seller created: {seller.Id} '{seller.Name}'.");
            return CreatedAtAction(nameof(GetById), new { id = seller.Id }, ToResponse(seller));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue creating the seller. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] SellerRequest request)
    {
        try
        {
            var seller = await _sellerRepository.GetByIdAsync(id);
            if (seller is null)
                return NotFound();

            seller.Name = request.Name.Trim();
            seller.Birthday = request.Birthday!.Value;

            await _sellerRepository.UpdateAsync(seller);

            _loggingService.LogInformation($"Seller updated: {seller.Id} '{seller.Name}'.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue updating the seller. Please try again later.";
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
            await _sellerRepository.DeleteAsync(id);
            _loggingService.LogInformation($"Seller deleted: {id}.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue deleting the seller. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    private static SellerResponse ToResponse(Seller seller) => new()
    {
        Id = seller.Id,
        Name = seller.Name,
        Birthday = seller.Birthday
    };
}
