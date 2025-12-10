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
    public class BranchRepository : IBranchRepository
    {
        private readonly AppDbContext _context;

        public BranchRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Branch>> GetAllAsync()
            => await _context.Branchs.ToListAsync();

        public async Task<Branch?> GetByIdAsync(string id)
            => await _context.Branchs.FindAsync(id);

        public async Task<Branch> CreateAsync(Branch branch)
        {
            _context.Branchs.Add(branch);
            await _context.SaveChangesAsync();
            return branch;
        }

        public async Task<Branch> UpdateAsync(Branch branch)
        {
            _context.Branchs.Update(branch);
            await _context.SaveChangesAsync();
            return branch;
        }

        public async Task DeleteAsync(string id)
        {
            var entity = await _context.Branchs.FindAsync(id);
            if (entity != null)
            {
                _context.Branchs.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }

}
