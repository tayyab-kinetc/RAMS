using Business.Dto.Definition;
using Business.Interfaces.Definition;
using Data.Entities;
using Data.Interfaces.Definition;

namespace Business.Services.Definition
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _repo;

        public BranchService(IBranchRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<BranchDto>> GetAllAsync()
        {
            var branches = await _repo.GetAllAsync();

            return branches.Select(b => new BranchDto
            {
                BID = b.BID,
                BName = b.BName,
                ContP = b.ContP,
                Adres = b.Adres
            });
        }

        public async Task<BranchDto?> GetByIdAsync(string id)
        {
            var b = await _repo.GetByIdAsync(id);
            if (b == null) return null;

            return new BranchDto
            {
                BID = b.BID,
                BName = b.BName,
                ContP = b.ContP,
                Adres = b.Adres
            };
        }

        public async Task<BranchDto> CreateAsync(BranchCreateDto dto)
        {
            var entity = new Branch
            {
                BID = dto.BID,
                BName = dto.BName,
                ContP = dto.ContP,
                Adres = dto.Adres
            };

            await _repo.CreateAsync(entity);

            return new BranchDto
            {
                BID = entity.BID,
                BName = entity.BName,
                ContP = entity.ContP,
                Adres = entity.Adres
            };
        }

        public async Task<BranchDto> UpdateAsync(string id, BranchUpdateDto dto)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Branch not found");

            // Manual property update
            if (dto.BName != null) entity.BName = dto.BName;
            if (dto.ContP != null) entity.ContP = dto.ContP;
            if (dto.Adres != null) entity.Adres = dto.Adres;

            await _repo.UpdateAsync(entity);

            return new BranchDto
            {
                BID = entity.BID,
                BName = entity.BName,
                ContP = entity.ContP,
                Adres = entity.Adres
            };
        }

        public async Task DeleteAsync(string id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
