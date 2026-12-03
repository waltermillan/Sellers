using Core.Entities;
using Core.Interfases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/salesHistoric")]
public class SaleHistoricController : ControllerBase
{
    private readonly ISaleHistoricRepository _saleHistoricRepository;
    private readonly ILoggingService _loggingService;

    public SaleHistoricController(ISaleHistoricRepository saleHistoricRepository, ILoggingService loggingService)
    {
        _saleHistoricRepository = saleHistoricRepository;
        _loggingService = loggingService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SaleHistoric>>> GetAll()
    {
        return Ok(await _saleHistoricRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleHistoric>> GetById(int id)
    {
        var saleHistoric = await _saleHistoricRepository.GetByIdAsync(id);
        return saleHistoric is null ? NotFound() : Ok(saleHistoric);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleHistoric>> Create([FromBody] SaleHistoric request)
    {
        var saleHistoric = new SaleHistoric
        {
            NumberOfSales = request.NumberOfSales,
            Status = request.Status,
            ProcessedDate = DateTime.UtcNow // set by the server, not trusted from the client
        };

        await _saleHistoricRepository.AddAsync(saleHistoric);

        _loggingService.LogInformation($"Sales historic registered: {saleHistoric.NumberOfSales} sales, status '{saleHistoric.Status}'.");
        return CreatedAtAction(nameof(GetById), new { id = saleHistoric.Id }, saleHistoric);
    }
}