using PMS.Business.DTO;

namespace PMS.Business.Interfaces;

public interface IPaintProductStockService
{
    Task<CreatePaintProductStockDTO> CreateAsync(CreatePaintProductStockDTO newStock);
    Task<IEnumerable<GetPaintProductStockDTO>> GetAllAsync();
    Task<GetPaintProductStockDTO?> GetByIdAsync(int id);
}