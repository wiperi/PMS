using PMS.Business.DTO;
using PMS.Business.Interfaces;

namespace PMS.Business.Services;

public class PaintProductService : IPaintProductService
{
    public Task<CreatePaintProductDTO> CreateAsync(CreatePaintProductDTO createPaintProductDTO)
    {
        Console.WriteLine("Creating a new paint product...");
        return Task.FromResult(createPaintProductDTO);
    }

    public Task<IEnumerable<GetPaintProductDTO>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<GetPaintProductDTO?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }
}
