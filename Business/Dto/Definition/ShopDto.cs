using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Dto.Definition
{
    public class ShopDto
    {
        public string? ShopId { get; set; }
        public string? Shop_DisplayName { get; set; }
        public string? Shop_OwnerName { get; set; }
        public string? Shop_Phone { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public bool? IsActive { get; set; }
    }
    public class UpdateShopDto
    {
        public string? Shop_DisplayName { get; set; }
        public string? Shop_OwnerName { get; set; }
        public string? Shop_Phone { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public bool? IsActive { get; set; }
    }
    public class CreateShopDto
    {
        public string? ShopId { get; set; }
        public string? Shop_DisplayName { get; set; }
        public string? Shop_OwnerName { get; set; }
        public string? Shop_Phone { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public bool? IsActive { get; set; }
    }
    public class PagedResult<T>
    {
        public IEnumerable<T>? Items { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

}
