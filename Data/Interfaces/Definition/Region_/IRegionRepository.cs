using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Entities;


namespace Data.Interfaces.Definition.Region_
{
    //internal class IRegionRepository
    //{
    //}
    public interface IRegionRepository
    {
        Task<IEnumerable<Region>> GetAllAsync();
        Task<Region?> GetByIdAsync(string id);
        Task<Region> AddAsync(Region region);
        Task<Region?> UpdateAsync(Region region);
        Task<bool> DeleteAsync(string id);
    }
}
