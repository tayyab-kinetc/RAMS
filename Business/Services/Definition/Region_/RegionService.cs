using Business.Dto.Definition.Region_;
using Business.Interfaces.Definition.Region_;
using Data.Entities;
using Data.Interfaces.Definition.Region_;


//
namespace Business.Services.Definition.Region_
{
    public class RegionService : IRegionService
    {
        private readonly IRegionRepository _repo;

        public RegionService(IRegionRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<RegionDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();

            return list.Select(x => new RegionDto
            {
                
                RegionName = x.RegionName,
                CompanyID = x.CompanyID,
                Remarks = x.Remarks
            });
        }

        public async Task<RegionD?> GetByIdAsync(string id)
        {
            var region = await _repo.GetByIdAsync(id);
            if (region == null) return null;

            return new RegionD
            {
                
                RegionName = region.RegionName,
                CompanyID = region.CompanyID,
                Remarks = region.Remarks
            };



        }

        public async Task<RegionDto> CreateAsync(CreateRegionDto dto)
        {
            var region = new Region
            {
                RegionID = dto.RegionID,
                RegionName = dto.RegionName,
                CompanyID = dto.CompanyID,
                Remarks = dto.Remarks
            };

            await _repo.AddAsync(region);
            

            return new RegionDto
            {
                RegionID = region.RegionID,
                RegionName = region.RegionName,
                CompanyID = region.CompanyID,
                Remarks = region.Remarks
            };
        }
       

        public async Task<RegionDto?> UpdateAsync(string id, UpdateRegionDto dto)
        {
            var region = new Region
            {
                RegionID = id.ToString(),
                RegionName = dto.RegionName,
                CompanyID = dto.CompanyID,
                Remarks = dto.Remarks
            };

            var updated = await _repo.UpdateAsync(region);
            if (updated == null) return null;

            return new RegionDto
            {
               
                RegionName = updated.RegionName,
                CompanyID = updated.CompanyID,
                Remarks = updated.Remarks
            };
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _repo.DeleteAsync(id);
        }
    }

}

