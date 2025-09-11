using PMS.Business.DTO;
using PMS.Business.Interfaces;

namespace PMS.Business.Services;

public class PaintProductService : IPaintProductService
{
    public Task<CreatePaintProductDTO> CreateAsync(CreatePaintProductDTO createPaintProductDTO)
    {
        Console.WriteLine("[Services]: Creating a new paint product...");
        return Task.FromResult(createPaintProductDTO);
    }

    public Task<IEnumerable<GetPaintProductDTO>> GetAllAsync()
    {
        Console.WriteLine("[Services]: Retrieving all paint products...");
        return Task.FromResult<IEnumerable<GetPaintProductDTO>>(new List<GetPaintProductDTO>());
    }

    public async Task<GetPaintProductDTO?> GetByIdAsync(int id)
    {
        Console.WriteLine($"[Services]: Retrieving paint product with ID: {id}...");
        return await Task.FromResult<GetPaintProductDTO?>(null);
    }
}
