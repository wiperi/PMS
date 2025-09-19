using System.Formats.Asn1;
using Microsoft.AspNetCore.Mvc;
using PMS.Business.Helpers;
using PMS.Business.Interfaces;

namespace PMS.API.Interfaces;

public abstract class ICRUDController<CreateDTO, GetDTO, Service> : ControllerBase
    where Service : ICRUDService<CreateDTO, GetDTO>
{
    protected readonly Service _service;

    public ICRUDController(Service service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceMessage<GetDTO>>> GetAsync(int id)
    {
        return Ok(new ServiceMessage<GetDTO>
        {
            IsSucceed = true,
            Message = "Paint product retrieved successfully.",
            Data = await _service.GetAsync(id)
        });
    }

    [HttpGet]
    public async Task<ActionResult<ServiceMessage<IEnumerable<GetDTO>>>> GetAllAsync()
    {
        var products = await _service.GetAllAsync();
        return Ok(new ServiceMessage<IEnumerable<GetDTO>>
        {
            IsSucceed = true,
            Message = "Paint products retrieved successfully.",
            Count = products.Count(),
            Data = products,
        });
    }

    [HttpPost]
    public async Task<ActionResult<ServiceMessage<GetDTO>>> CreateAsync(CreateDTO dto)
    {
        var createdProduct = await _service.CreateAsync(dto);

        return Created($"api/PaintProducts/{(createdProduct as dynamic).Id}", new ServiceMessage<GetDTO>
        {
            IsSucceed = true,
            Message = "Paint product created successfully.",
            Data = createdProduct
        });
    }
    
    // Task<ActionResult<ServiceMessage>> UpdateAsync(int id, TCreateDTO dto);
    // Task<ActionResult<ServiceMessage>> DeleteAsync(int id);
}