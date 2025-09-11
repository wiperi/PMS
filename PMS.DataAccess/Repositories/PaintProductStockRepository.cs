using Microsoft.EntityFrameworkCore;
using PMS.DataAccess.Repositories.Interfaces;
using PMS.Models.Entities;

namespace PMS.DataAccess.Repositories;

public class PaintProductStockRepository : IPaintProductStockRepository
{
    private readonly PmsDbContext _context;

    public PaintProductStockRepository(PmsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PaintProductStock>> GetAllAsync()
    {
        return await _context.PaintProductStocks.ToListAsync();
    }

    public async Task<PaintProductStock> GetByIdAsync(int id)
    {
        var stock = await _context.PaintProductStocks.FindAsync(id);
        if (stock == null)
        {
            throw new KeyNotFoundException($"Paint product stock with ID {id} not found.");
        }
        return stock;
    }

    public async Task CreateAsync(PaintProductStock entity)
    {
        await _context.PaintProductStocks.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PaintProductStock entity)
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