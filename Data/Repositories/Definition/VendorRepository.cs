using Data;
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
    public class VendorRepository : IVendorRepository
    {
        private readonly AppDbContext _context;

        public VendorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vendors>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _context.Vendor
                .Where(x => !x.IsDeleted)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Vendors?> GetByIdAsync(int id)
        {
            return await _context.Vendor
                .FirstOrDefaultAsync(x => x.VendorId == id && !x.IsDeleted);
        }

        public async Task<Vendors> CreateAsync(Vendors vendor)
        {
            _context.Vendor.Add(vendor);
            await _context.SaveChangesAsync();
            return vendor;
        }

        public async Task<Vendors?> UpdateAsync(Vendors vendor)
        {
            var existing = await _context.Vendor.FindAsync(vendor.VendorId);
            if (existing == null || existing.IsDeleted) return null;

            _context.Entry(existing).CurrentValues.SetValues(vendor);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id, int deletedBy)
        {
            var vendor = await _context.Vendors.FindAsync(id);
            if (vendor == null) return false;

            vendor.IsDeleted = true;
            vendor.DeletedBy = deletedBy;
            vendor.DeletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}

