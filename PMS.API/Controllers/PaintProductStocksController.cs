
using Microsoft.AspNetCore.Mvc;
using PMS.Business.DTO;
using PMS.Business.Helpers;
using PMS.Business.Interfaces;

namespace PMS.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class PaintProductStocksController : ControllerBase
{
    private readonly IPaintProductStockService _paintProductStockService;
    private readonly ILogger<PaintProductStocksController> _logger;

    public PaintProductStocksController(ILogger<PaintProductStocksController> logger,
        IPaintProductStockService paintProductStockService)
    {
        _logger = logger;
        _paintProductStockService = paintProductStockService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetPaintProductStockDTO>>> GetAllAsync()
    {
        _logger.LogInformation("[Controller]: Retrieving all paint product stocks.");
        var stocks = await _paintProductStockService.GetAllAsync();
        return Ok(
            new ServiceMessage<IEnumerable<GetPaintProductStockDTO>>
            {
                IsSucceed = true,
                Message = "Paint product stocks retrieved successfully.",
                Count = stocks.Count(),
                Data = stocks,
            }
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetPaintProductStockDTO>> GetAsync(int id)
    {
        _logger.LogInformation("[Controller]: Retrieving paint product stock by ID.");

        var stock = await _paintProductStockService.GetByIdAsync(id);

        if (stock is null)
        {
            return NotFound(new ServiceMessage
            {
                IsSucceed = false,
                Message = "Paint product stock not found."
            });
        }
        else
        {
            return Ok(new ServiceMessage<GetPaintProductStockDTO>
            {
                IsSucceed = true,
                Message = "Paint product stock retrieved successfully.",
                Data = stock
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<CreatePaintProductStockDTO>> CreateAsync([FromBody] CreatePaintProductStockDTO newStock)
    {
        await _paintProductStockService.CreateAsync(newStock);

        return CreatedAtAction(nameof(GetAsync), new { id = newStock.PaintProductId }, new ServiceMessage<CreatePaintProductStockDTO>
        {
            IsSucceed = true,
            Message = "Paint product stock created successfully.",
            Data = newStock
        });
    }
}

