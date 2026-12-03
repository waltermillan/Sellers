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
    public async Task<ActionResult<IEnumerable<SellerResponse>>> GetAll([FromQuery] int? page = null, [FromQuery] int? pageSize = null)
    {
        // Without paging parameters the whole list is returned
        if (page is null && pageSize is null)
        {
            var sellers = await _sellerRepository.GetAllAsync();
            return Ok(sellers.Select(ToResponse));
        }

        var pageNumber = page ?? 1;
        var size = pageSize ?? 20;
        if (pageNumber < 1 || size < 1 || size > 100)
            return BadRequest(new { Message = "page must be 1 or greater and pageSize between 1 and 100." });

        var (items, totalCount) = await _sellerRepository.GetPageAsync(pageNumber, size);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items.Select(ToResponse));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SellerResponse>> GetById(int id)
    {
        var seller = await _sellerRepository.GetByIdAsync(id);
        return seller is null ? NotFound() : Ok(ToResponse(seller));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SellerResponse>> Create([FromBody] SellerRequest request)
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

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] SellerRequest request)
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

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id)
    {
        await _sellerRepository.DeleteAsync(id);
        _loggingService.LogInformation($"Seller deleted: {id}.");
        return NoContent();
    }

    private static SellerResponse ToResponse(Seller seller) => new()
    {
        Id = seller.Id,
        Name = seller.Name,
        Birthday = seller.Birthday
    };
}
