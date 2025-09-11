using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using PMS.Business.DTO;
using PMS.Business.Helpers;
using PMS.Business.Interfaces;
using PMS.Models.Entities;

namespace PMS.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class PaintProductsController : ControllerBase
{
    private readonly IPaintProductService _paintProductService;
    private readonly ILogger<PaintProductsController> _logger;

    public PaintProductsController(ILogger<PaintProductsController> logger,
        IPaintProductService paintProductService)
    {
        _logger = logger;
        _paintProductService = paintProductService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetPaintProductDTO>>> GetAllAsync()
    {
        _logger.LogInformation("[Controller]: Retrieving all paint products.");
        var products = await _paintProductService.GetAllAsync();
        return Ok(
            new ServiceMessage<IEnumerable<GetPaintProductDTO>>
            {
                IsSucceed = true,
                Message = "Paint products retrieved successfully.",
                Count = products.Count(),
                Data = products,
            }
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetPaintProductDTO>> GetAsync(int id)
    {
        _logger.LogInformation("[Controller]: Retrieving paint product by ID.");

        var product = await _paintProductService.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound(new ServiceMessage
            {
                IsSucceed = false,
                Message = "Paint product not found."
            });
        }
        else
        {
            return Ok(new ServiceMessage<GetPaintProductDTO>
            {
                IsSucceed = true,
                Message = "Paint product retrieved successfully.",
                Data = product
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<CreatePaintProductDTO>> CreateAsync([FromBody] CreatePaintProductDTO newProduct)
    {
        await _paintProductService.CreateAsync(newProduct);

        return CreatedAtAction(nameof(GetAsync), new { id = newProduct.Id }, new ServiceMessage<CreatePaintProductDTO>
        {
            IsSucceed = true,
            Message = "Paint product created successfully.",
            Data = newProduct
        });
    }
}

