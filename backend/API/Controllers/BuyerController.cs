using Core.DTOs;
using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/buyers")]
public class BuyerController : ControllerBase
{
    private readonly IBuyerRepository _buyerRepository;
    private readonly ILoggingService _loggingService;

    public BuyerController(IBuyerRepository buyerRepository, ILoggingService loggingService)
    {
        _buyerRepository = buyerRepository;
        _loggingService = loggingService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<BuyerResponse>>> GetAll()
    {
        try
        {
            var buyers = await _buyerRepository.GetAllAsync();
            return Ok(buyers.Select(ToResponse));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the buyers. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BuyerResponse>> GetById(int id)
    {
        try
        {
            var buyer = await _buyerRepository.GetByIdAsync(id);
            return buyer is null ? NotFound() : Ok(ToResponse(buyer));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the buyer. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BuyerResponse>> Create([FromBody] CreateBuyerRequest request)
    {
        try
        {
            var buyer = new Buyer
            {
                Name = request.Name,
                SocialSecurityNumber = string.IsNullOrWhiteSpace(request.SocialSecurityNumber) ? null : request.SocialSecurityNumber.Trim()
            };

            await _buyerRepository.AddAsync(buyer);

            // The social security number is never written to the logs
            _loggingService.LogInformation($"Buyer created: {buyer.Id} '{buyer.Name}'.");
            return CreatedAtAction(nameof(GetById), new { id = buyer.Id }, ToResponse(buyer));
        }
        catch (Exception ex)
        {
            const string message = "There was an issue creating the buyer. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateBuyerRequest request)
    {
        try
        {
            var buyer = await _buyerRepository.GetByIdAsync(id);
            if (buyer is null)
                return NotFound();

            buyer.Name = request.Name;
            if (!string.IsNullOrWhiteSpace(request.SocialSecurityNumber))
                buyer.SocialSecurityNumber = request.SocialSecurityNumber.Trim();

            await _buyerRepository.UpdateAsync(buyer);

            _loggingService.LogInformation($"Buyer updated: {buyer.Id} '{buyer.Name}'.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue updating the buyer. Please try again later.";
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
            await _buyerRepository.DeleteAsync(id);
            _loggingService.LogInformation($"Buyer deleted: {id}.");
            return NoContent();
        }
        catch (Exception ex)
        {
            const string message = "There was an issue deleting the buyer. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    private static BuyerResponse ToResponse(Buyer buyer) => new()
    {
        Id = buyer.Id,
        Name = buyer.Name,
        SocialSecurityNumber = Mask(buyer.SocialSecurityNumber)
    };

    // Keeps only the last 4 characters visible: "123456789" -> "*****6789"
    private static string Mask(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value.Length <= 4
            ? new string('*', value.Length)
            : new string('*', value.Length - 4) + value[^4..];
    }
}
