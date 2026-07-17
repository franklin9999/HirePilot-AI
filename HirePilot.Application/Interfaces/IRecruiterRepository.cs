using HirePilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Interfaces
{
    public interface IRecruiterRepository
    {
        Task<IEnumerable<Recruiter>> GetAllAsync();
        Task<Recruiter?> GetByIdAsync(int id);
        Task AddAsync(Recruiter recruiter);
        Task UpdateAsync(Recruiter recruiter);
        Task DeleteAsync(Recruiter recruiter);
    }
}
