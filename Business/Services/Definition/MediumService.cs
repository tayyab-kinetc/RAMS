using Business.Dto.Definition;
using Business.Interfaces.Definition;
using Data.Entities;
using Data.Interfaces.Definition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services.Definition
{
    public class MediumService : IMediumService
    {
        private readonly IMediumRepository _repo;

        public MediumService(IMediumRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<MediumDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Select(x => new MediumDto
            {
                MedID = x.MedID,
                MedName = x.MedName,
                Abbr = x.Abbr,
                Nature = x.Nature,
                Remarks = x.Remarks,
                Type = x.Type,
                Complanc = x.Complanc,
                
                COrder = x.COrder,
                BOrder = x.BOrder
            }).ToList();
        }

        public async Task<MediumDto?> GetByIdAsync(string id)
        {
            var x = await _repo.GetByIdAsync(id);
            if (x == null) return null;

            return new MediumDto
            {
                MedID = x.MedID,
                MedName = x.MedName,
                Abbr = x.Abbr,
                Nature = x.Nature,
                Remarks = x.Remarks,
                Type = x.Type,
                Complanc = x.Complanc,
                COrder = x.COrder,
                BOrder = x.BOrder
            };
        }

        public async Task<MediumDto> CreateAsync(MediumCreateDto dto)
        {
            var entity = new Medium
            {
                MedID = dto.MedID,
                MedName = dto.MedName,
                Abbr = dto.Abbr,
                Nature = dto.Nature,
                Remarks = dto.Remarks,
                Type = dto.Type,
                Complanc = dto.Complanc,
                COrder = dto.COrder,
                BOrder = dto.BOrder
            };

            var created = await _repo.CreateAsync(entity);

            return new MediumDto
            {
                MedID = created.MedID
            };
        }

        public async Task<MediumDto> UpdateAsync(string id, MediumUpdateDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new Exception("Medium not found");

            entity.MedName = dto.MedName;
            entity.Abbr = dto.Abbr;
            entity.Nature = dto.Nature;
            entity.Remarks = dto.Remarks;
            entity.Type = dto.Type;
            entity.Complanc = dto.Complanc;
            entity.COrder = dto.COrder;
            entity.BOrder = dto.BOrder;

            var updated = await _repo.UpdateAsync(entity);

            return new MediumDto
            {
                MedID = updated.MedID
            };
        }

        public async Task DeleteAsync(string id)
            => await _repo.DeleteAsync(id);
    }
}
