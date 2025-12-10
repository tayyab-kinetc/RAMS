using Business.Dto.Definition;
using Business.Interfaces.Definition;
using Data.Entities;
using Data.Interfaces.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Business.Services.Definition
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _repository;

        public CityService(ICityRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CityDto>> GetAllAsync()
        {
            var cities = await _repository.GetAllAsync();

            return cities.Select(c => new CityDto
            {
                CityId = c.CityId,
                CityName = c.CityName,
                RegionId = c.RegionId,
                Remarks = c.Remarks
               
            });
            
        }

        public async Task<CityDto> GetByIdAsync(string id)
        {
            var city = await _repository.GetByIdAsync(id);
            if (city == null) return null;

            return new CityDto
            {
                CityId = city.CityId,
                CityName = city.CityName,
                RegionId = city.RegionId,
                Remarks = city.Remarks

            };
        }

        public async Task<CityDto> CreateAsync(CityCreateDto dto)
        {
            var entity = new City
            {
                //for auto ramdon-id generate 
                //Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper(),
                CityId = dto.CityId,
                 CityName = dto.CityName,
                RegionId = dto.RegionId,
                Remarks = dto.Remarks
            };

            var created = await _repository.AddAsync(entity);

            return new CityDto
            {
                CityId = created.CityId,
                CityName = created.CityName,
                RegionId = created.RegionId,
                Remarks = created.Remarks
            };
        }

        public async Task<CityDto> UpdateAsync(string id, CityUpdateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            // Update properties manually
            existing.CityName = dto.CityName;
            existing.RegionId = dto.RegionId;
            existing.Remarks = dto.Remarks;
            

            var updated = await _repository.UpdateAsync(existing);

            return new CityDto
            {
                CityId = updated.CityId,
                CityName = updated.CityName,
                RegionId = updated.RegionId,
                Remarks = updated.Remarks
               
            };
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
