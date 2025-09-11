using AutoMapper;
using PMS.Business.DTO;
using PMS.Business.Interfaces;
using PMS.DataAccess.Repositories.Interfaces;
using PMS.Models.Entities;

namespace PMS.Business.Services;

public class PaintProductService : IPaintProductService
{
    private readonly IPaintProductRepository _repository;
    private readonly IMapper _mapper;

    public PaintProductService(IPaintProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CreatePaintProductDTO> CreateAsync(CreatePaintProductDTO createPaintProductDTO)
    {
        Console.WriteLine("[Services]: Creating a new paint product...");
        
        // Map DTO to Entity
        var entity = _mapper.Map<PaintProduct>(createPaintProductDTO);
        
        // Save to database
        await _repository.CreateAsync(entity);
        
        // Return the created product as DTO
        return _mapper.Map<CreatePaintProductDTO>(entity);
    }

    public async Task<IEnumerable<GetPaintProductDTO>> GetAllAsync()
    {
        Console.WriteLine("[Services]: Retrieving all paint products...");
        
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<GetPaintProductDTO>>(entities);
    }

    public async Task<GetPaintProductDTO?> GetByIdAsync(int id)
    {
        Console.WriteLine($"[Services]: Retrieving paint product with ID: {id}...");
        
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<GetPaintProductDTO>(entity);
        }
        catch (KeyNotFoundException)
        {
            return null;
        }
    }
}
