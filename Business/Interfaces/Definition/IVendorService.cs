using Business.Dto.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Definition
{
    public interface IVendorService
    {
        Task<IEnumerable<VendorDto>> GetPagedAsync(int page, int size);
        Task<VendorDto?> GetByIdAsync(int id);
        Task<VendorDto> CreateAsync(CreateVendorDto dto);
        Task<VendorDto?> UpdateAsync(int id, UpdateVendorDto dto);
        Task<bool> DeleteAsync(int id, int deletedBy);
    }
}
