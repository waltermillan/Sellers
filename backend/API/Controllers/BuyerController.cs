using Core.DTOs;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Thin controller: translates HTTP requests into calls to the buyer service.
// Missing records (404) and broken business rules (400) are handled by the global exception handler.
[Authorize]
[ApiController]
[Route("api/buyers")]
public class BuyerController : ControllerBase
{
    private readonly IBuyerService _buyerService;

    public BuyerController(IBuyerService buyerService)
    {
        _buyerService = buyerService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BuyerResponse>>> GetAll()
    {
        return Ok(await _buyerService.GetAllAsync());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BuyerResponse>> GetById(int id)
    {
        return Ok(await _buyerService.GetByIdAsync(id));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BuyerResponse>> Create([FromBody] CreateBuyerRequest request)
    {
        var buyer = await _buyerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = buyer.Id }, buyer);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBuyerRequest request)
    {
        await _buyerService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _buyerService.DeleteAsync(id);
        return NoContent();
    }
}