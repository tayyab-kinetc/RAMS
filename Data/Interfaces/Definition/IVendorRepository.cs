using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Definition
{
    public interface IVendorRepository
    {
        Task<IEnumerable<Vendors>> GetPagedAsync(int pageNumber, int pageSize);
        Task<Vendors?> GetByIdAsync(int id);
        Task<Vendors> CreateAsync(Vendors vendor);
        Task<Vendors?> UpdateAsync(Vendors vendor);
        Task<bool> DeleteAsync(int id, int deletedBy);
    }
}
