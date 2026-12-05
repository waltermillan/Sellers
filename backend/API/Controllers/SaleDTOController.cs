using Core.DTOs;
using Core.Helpers;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// Thin controller: sales with the names of their seller, buyer and product.
// Missing records (404) are handled by the global exception handler.
[Authorize]
[ApiController]
[Route("api/sales")]
public class SaleDTOController : ControllerBase
{
    private readonly ISaleDTOService _saleDTOService;

    public SaleDTOController(ISaleDTOService saleDTOService)
    {
        _saleDTOService = saleDTOService;
    }

    // Without paging parameters the whole list is returned; with them, one page plus the total in X-Total-Count
    [HttpGet("dto")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<SaleDTO>>> GetAllSales([FromQuery] int? page = null, [FromQuery] int? pageSize = null)
    {
        if (page is null && pageSize is null)
            return Ok(await _saleDTOService.GetAllAsync());

        var (items, totalCount) = await _saleDTOService.GetPageAsync(page ?? 1, pageSize ?? Paging.DefaultPageSize);
        Response.Headers["X-Total-Count"] = totalCount.ToString();
        return Ok(items);
    }

    [HttpGet("{id}/dto")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SaleDTO>> GetSaleDTO(int id)
    {
        return Ok(await _saleDTOService.GetByIdAsync(id));
    }
}
