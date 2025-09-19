using AutoMapper;
using PMS.Business.DTO;
using PMS.Business.Exceptions;
using PMS.Business.Interfaces;
using PMS.DataAccess.Repositories.Interfaces;
using PMS.Models.Entities;

namespace PMS.Business.Services;

public class PaintProductStockService : IPaintProductStockService
{
    private readonly IPaintProductStockRepository _repository;
    private readonly IMapper _mapper;

    public PaintProductStockService(IPaintProductStockRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GetPaintProductStockDTO> CreateAsync(CreatePaintProductStockDTO createStockDTO)
    {
        Console.WriteLine("[Services]: Creating a new paint product stock...");

        // Map DTO to Entity
        var entity = _mapper.Map<PaintProductStock>(createStockDTO);

        // Save to database
        await _repository.CreateAsync(entity);

        // Return the created stock as DTO
        return _mapper.Map<GetPaintProductStockDTO>(entity);
    }

    public async Task<IEnumerable<GetPaintProductStockDTO>> GetAllAsync()
    {
        Console.WriteLine("[Services]: Retrieving all paint product stocks...");

        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<GetPaintProductStockDTO>>(entities);
    }

    public async Task<GetPaintProductStockDTO> GetAsync(int id)
    {
        Console.WriteLine($"[Services]: Retrieving paint product stock with ID: {id}...");

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new ResourceNotFoundException("PaintProductStock", id);
        }
        return _mapper.Map<GetPaintProductStockDTO>(entity);
    }
}