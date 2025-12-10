using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Definition
{
    public interface ICityRepository
    {
        Task<IEnumerable<City>> GetAllAsync();
        Task<City> GetByIdAsync(string id);
        Task<City> AddAsync(City city);
        Task<City> UpdateAsync(City city);
        Task<bool> DeleteAsync(string id);
    }

}
