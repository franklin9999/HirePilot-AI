using HirePilot.Application.DTOs.Recruiters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Interfaces.Services
{
    public interface IRecruiterService
    {
        Task<IEnumerable<RecruiterDto>> GetAllAsync();
        Task<RecruiterDto?> GetByIdAsync(int id);
        Task AddAsync(CreateRecruiterDto dto);
        Task UpdateAsync(int id, UpdateRecruiterDto dto);
        Task DeleteAsync(int id);
    }
}
