using System;
using PMS.Business.DTO;

namespace PMS.Business.Interfaces;

public interface IPaintProductService
{
    Task<CreatePaintProductDTO> CreateAsync(CreatePaintProductDTO newProduct);
    Task<IEnumerable<GetPaintProductDTO>> GetAllAsync();
    Task<GetPaintProductDTO?> GetByIdAsync(int id);
}

