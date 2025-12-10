using Business.Dto.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces.Definition
{
    public interface IShopService
    {
        Task<PagedResult<ShopDto>> GetPagedAsync(int pageNumber, int pageSize);
        Task<ShopDto> GetByIdAsync(string id);
        Task<ShopDto> CreateAsync(CreateShopDto dto);
        Task<ShopDto> UpdateAsync(string id, UpdateShopDto dto);
        Task<bool> DeleteAsync(string id);
    }
}
