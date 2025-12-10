using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces.Definition
{
    public interface IMediumRepository
    {
        Task<List<Medium>> GetAllAsync();
        Task<Medium?> GetByIdAsync(string id);
        Task<Medium> CreateAsync(Medium entity);
        Task<Medium> UpdateAsync(Medium entity);
        Task DeleteAsync(string id);
    }
}
