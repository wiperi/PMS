using PMS.Business.DTO;
using PMS.Business.Helpers;

namespace PMS.Business.Interfaces;

public interface IPaintProductService
{
    Task<CreatePaintProductDTO> CreateAsync(CreatePaintProductDTO newProduct);
    Task<IEnumerable<GetPaintProductDTO>> GetAllAsync();
    Task<ServiceMessage<GetPaintProductDTO>> GetByIdAsync(int id);
}

