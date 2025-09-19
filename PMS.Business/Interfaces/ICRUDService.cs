using PMS.Business.DTO;

namespace PMS.Business.Interfaces;

public interface ICRUDService<CreateDTO, GetDTO>
{
    Task<GetDTO> CreateAsync(CreateDTO newEntity);
    Task<IEnumerable<GetDTO>> GetAllAsync();
    Task<GetDTO> GetAsync(int id);

    // Task UpdateAsync(int id, CreateDTO updatedEntity);
    // Task DeleteAsync(int id);
}

