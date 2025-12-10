using Business.Dto.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Definition
{
    public interface IBranchService
    {
        Task<IEnumerable<BranchDto>> GetAllAsync();
        Task<BranchDto?> GetByIdAsync(string id);
        Task<BranchDto> CreateAsync(BranchCreateDto dto);
        Task<BranchDto> UpdateAsync(string id, BranchUpdateDto dto);
        Task DeleteAsync(string id);
    }

}
