using Core.DTOs;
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

    [HttpGet("dto")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SaleDTO>>> GetAllSales()
    {
        return Ok(await _saleDTOService.GetAllAsync());
    }

    [HttpGet("{id}/dto")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SaleDTO>> GetSaleDTO(int id)
    {
        return Ok(await _saleDTOService.GetByIdAsync(id));
    }
}
