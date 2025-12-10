using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Entities;
using Data.Interfaces.Definition.Region_;



namespace Data.Repositories.Definition.Region_
{
    public class RegionRepository : IRegionRepository
    {
        private readonly AppDbContext _context;

        public RegionRepository(AppDbContext context) => _context = context;
        public async Task<IEnumerable<Region>> GetAllAsync()
        {
            return await _context.Regions.ToListAsync();
        }

        public async Task<Region?> GetByIdAsync(string id)
        {
            return await _context.Regions.FindAsync(id);
        }

        public async Task<Region> AddAsync(Region region)
        {
            _context.Regions.Add(region);
            await _context.SaveChangesAsync();
            return region;
        }
       
        public async Task<Region?> UpdateAsync(Region region)
        {
            var exist = await _context.Regions.FindAsync(region.RegionID);
            if (exist == null) return null;

            exist.RegionName = region.RegionName;
            exist.CompanyID = region.CompanyID;
            exist.Remarks = region.Remarks;

            await _context.SaveChangesAsync();
            return exist;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null) return false;

            _context.Regions.Remove(region);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
