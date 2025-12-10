using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Definition
{
    public interface IBranchRepository
    {
        Task<IEnumerable<Branch>> GetAllAsync();
        Task<Branch?> GetByIdAsync(string id);
        Task<Branch> CreateAsync(Branch branch);
        Task<Branch> UpdateAsync(Branch branch);
        Task DeleteAsync(string id);
    }

}
