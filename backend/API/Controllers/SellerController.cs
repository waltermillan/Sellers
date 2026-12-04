using Core.DTOs;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Thin controller: translates HTTP requests into calls to the seller service.
// Missing records (404) and broken business rules (400) are handled by the global exception handler.
[Authorize]
[ApiController]
[Route("api/sellers")]
public class SellerController : ControllerBase
{
    private const int DefaultPageSize = 20;

    private readonly ISellerService _sellerService;

    public SellerController(ISellerService sellerService)
    {
        _sellerService = sellerService;
    }

    // Without paging parameters the whole list is returned; with them, one page plus the total in X-Total-Count
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<SellerResponse>>> GetAll([FromQuery] int? page = null, [FromQuery] int? pageSize = null)
    {
        if (page is null && pageSize is null)
            return Ok(await _sellerService.GetAllAsync());

        var (items, totalCount) = await _sellerService.GetPageAsync(page ?? 1, pageSize ?? DefaultPageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SellerResponse>> GetById(int id)
    {
        return Ok(await _sellerService.GetByIdAsync(id));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SellerResponse>> Create([FromBody] SellerRequest request)
    {
        var seller = await _sellerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = seller.Id }, seller);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] SellerRequest request)
    {
        await _sellerService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _sellerService.DeleteAsync(id);
        return NoContent();
    }
}