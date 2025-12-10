using Business.Dto.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Definition
{
    public interface ICityService
    {
        Task<IEnumerable<CityDto>> GetAllAsync();
        Task<CityDto> GetByIdAsync(string id);
        Task<CityDto> CreateAsync(CityCreateDto dto);
        Task<CityDto> UpdateAsync(string id, CityUpdateDto dto);
        Task<bool> DeleteAsync(string id);
    }

}
