using Business.Dto.Definition;
using Business.Interfaces.Definition;
using Data.Entities;
using Data.Interfaces.Definition;
using Data.Repositories.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services.Definition
{
    public class ShopService : IShopService
    {
        private readonly IShopRepository _repo;

        public ShopService(IShopRepository repo)
        {
            _repo = repo;
        }

       
        public async Task<PagedResult<ShopDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var (shops, totalCount) = await _repo.GetPagedAsync(pageNumber, pageSize);

            return new PagedResult<ShopDto>
            {
                Items = shops.Select(s => new ShopDto
                {
                    ShopId = s.shop_Id,
                    Shop_DisplayName = s.Shop_DisplayName,
                    Shop_OwnerName = s.Shop_OwnerName,
                    Shop_Phone = s.Shop_Phone,
                    City = s.City,
                    District = s.District,
                    IsActive = s.IsActive
                }),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ShopDto> GetByIdAsync(string id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return null;

            return new ShopDto
            {
                ShopId = s.shop_Id,
                Shop_DisplayName = s.Shop_DisplayName,
                Shop_OwnerName = s.Shop_OwnerName,
                Shop_Phone = s.Shop_Phone,
                City = s.City,
                District = s.District,
                IsActive = s.IsActive
            };
        }

        public async Task<ShopDto> CreateAsync(CreateShopDto dto)
        {
            var shop = new Shops
            {
                //Guid.NewGuid().ToString("N").Substring(0, 15),
                shop_Id = dto.ShopId,
                Shop_DisplayName = dto.Shop_DisplayName,
                Shop_OwnerName = dto.Shop_OwnerName,
                Shop_Phone = dto.Shop_Phone,
                City = dto.City,
                District = dto.District,
                IsActive = dto.IsActive
            };

            var created = await _repo.CreateAsync(shop);

            return await GetByIdAsync(created.shop_Id);
        }

        public async Task<ShopDto> UpdateAsync(string id, UpdateShopDto dto)
        {
            var shop = await _repo.GetByIdAsync(id);
            if (shop == null) return null;

            shop.Shop_DisplayName = dto.Shop_DisplayName;
            shop.Shop_OwnerName = dto.Shop_OwnerName;
            shop.Shop_Phone = dto.Shop_Phone;
            shop.City = dto.City;
            shop.District = dto.District;
            shop.IsActive = dto.IsActive;

            await _repo.UpdateAsync(shop);

            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(string id)
            => await _repo.DeleteAsync(id);
    }

}
