using Microsoft.AspNetCore.Mvc;
using PMS.Business.Helpers;

namespace PMS.API.Interfaces;

public interface ICRUDController<TCreateDTO, TGetDTO>
{
    Task<ActionResult<ServiceMessage<IEnumerable<TGetDTO>>>> GetAllAsync();
    Task<ActionResult<ServiceMessage<TGetDTO>>> GetAsync(int id);
    Task<ActionResult<ServiceMessage<TGetDTO>>> CreateAsync(TCreateDTO dto);
    
    // Task<ActionResult<ServiceMessage>> UpdateAsync(int id, TCreateDTO dto);
    // Task<ActionResult<ServiceMessage>> DeleteAsync(int id);
}