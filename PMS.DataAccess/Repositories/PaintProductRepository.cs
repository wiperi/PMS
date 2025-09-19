using Microsoft.EntityFrameworkCore;
using PMS.DataAccess.Repositories.Interfaces;
using PMS.Models.Entities;

namespace PMS.DataAccess.Repositories;

public class PaintProductRepository : IPaintProductRepository
{
    private readonly PmsDbContext _context;

    public PaintProductRepository(PmsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PaintProduct>> GetAllAsync()
    {
        return await _context.PaintProducts.ToListAsync();
    }

    public async Task<PaintProduct?> GetByIdAsync(int id)
    {
        return await _context.PaintProducts.FindAsync(id);
    }

    public async Task CreateAsync(PaintProduct entity)
    {
        await _context.PaintProducts.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PaintProduct entity)
    {
        await Task.Run(() =>
        {
            throw new NotImplementedException();
        });
    }

    public async Task DeleteByIdAsync(int id)
    {
        await Task.Run(() =>
        {
            throw new NotImplementedException();
        });
    }
}