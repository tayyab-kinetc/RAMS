using Data.Entities;
using Data.Interfaces.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Definition
{
    public class MediumRepository : IMediumRepository
    {
        private readonly AppDbContext _context;

        public MediumRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Medium>> GetAllAsync()
            => await _context.Mediums.ToListAsync();

        public async Task<Medium?> GetByIdAsync(string id)
            => await _context.Mediums.FindAsync(id);

        public async Task<Medium> CreateAsync(Medium entity)
        {
            _context.Mediums.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Medium> UpdateAsync(Medium entity)
        {
            _context.Mediums.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(string id)
        {
            var result = await _context.Mediums.FindAsync(id);
            if (result != null)
            {
                _context.Mediums.Remove(result);
                await _context.SaveChangesAsync();
            }
        }
    }
}
