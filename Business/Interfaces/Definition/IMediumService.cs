using Business.Dto.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Definition
{
    public interface IMediumService
    {
        Task<List<MediumDto>> GetAllAsync();
        Task<MediumDto?> GetByIdAsync(string id);
        Task<MediumDto> CreateAsync(MediumCreateDto dto);
        Task<MediumDto> UpdateAsync(string id, MediumUpdateDto dto);
        Task DeleteAsync(string id);
    }
}
