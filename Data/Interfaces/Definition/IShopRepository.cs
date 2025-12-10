using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Definition
{
    public interface IShopRepository
    {
    
        Task<(IEnumerable<Shops> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
        Task<Shops> GetByIdAsync(string id);
        Task<Shops> CreateAsync(Shops shop);
        Task<Shops> UpdateAsync(Shops shop);
        Task<bool> DeleteAsync(string id);
    }
}
