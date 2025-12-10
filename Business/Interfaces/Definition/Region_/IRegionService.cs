using Business.Dto.Definition.Region_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Definition.Region_
{
    public interface IRegionService
    {
        Task<IEnumerable<RegionDto>> GetAllAsync();
        Task<RegionD?> GetByIdAsync(string id);
        Task<RegionDto> CreateAsync(CreateRegionDto dto);
        Task<RegionDto?> UpdateAsync(string id, UpdateRegionDto dto);
        Task<bool> DeleteAsync(string id);
    }


}
