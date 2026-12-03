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
        try
        {
            return Ok(await _saleHistoricRepository.GetAllAsync());
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the sales historic. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleHistoric>> GetById(int id)
    {
        try
        {
            var saleHistoric = await _saleHistoricRepository.GetByIdAsync(id);
            return saleHistoric is null ? NotFound() : Ok(saleHistoric);
        }
        catch (Exception ex)
        {
            const string message = "There was an issue retrieving the sales historic record. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SaleHistoric>> Create([FromBody] SaleHistoric request)
    {
        try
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
        catch (Exception ex)
        {
            const string message = "There was an issue registering the sales historic. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }
}