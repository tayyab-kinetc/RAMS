using Data;
using Data.Entities;
using Data.Interfaces.Definition;
using Microsoft.EntityFrameworkCore;

public class CityRepository : ICityRepository
{
    private readonly AppDbContext _context;

    public CityRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<City>> GetAllAsync()
    {
        return await _context.Citys.ToListAsync();
    }

    public async Task<City?> GetByIdAsync(string id)
    {
        return await _context.Citys.FindAsync(id);
    }

    public async Task<City> AddAsync(City city)
    {
        _context.Citys.Add(city);
        await _context.SaveChangesAsync();
        return city;
    }

    public async Task<City> UpdateAsync(City city)
    {
        _context.Citys.Update(city);
        await _context.SaveChangesAsync();
        return city;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var entity = await _context.Citys.FindAsync(id);
        if (entity == null) return false;

        _context.Citys.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
