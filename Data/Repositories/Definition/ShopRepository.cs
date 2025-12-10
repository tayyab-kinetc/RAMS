using Data;
using Data.Entities;
using Data.Repositories.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Data.Interfaces.Definition;

namespace Data.Repositories.Definition
{


    public class ShopRepository : IShopRepository
    {
        private readonly AppDbContext _context;

        public ShopRepository(AppDbContext context)
        {
            _context = context;
        }

        

        public async Task<(IEnumerable<Shops> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Shop.AsNoTracking();

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.shop_Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }




        public async Task<Shops> GetByIdAsync(string id)
            => await _context.Shop.FindAsync(id);

        public async Task<Shops> CreateAsync(Shops shop)
        {
            _context.Shop.Add(shop);
            await _context.SaveChangesAsync();
            return shop;
        }

        public async Task<Shops> UpdateAsync(Shops shop)
        {
            _context.Shop.Update(shop);
            await _context.SaveChangesAsync();
            return shop;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var shop = await _context.Shop.FindAsync(id);
            if (shop == null) return false;

            _context.Shop.Remove(shop);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}