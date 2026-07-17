using HirePilot.Application.DTOs.Candidates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Interfaces.Services
{
    public interface ICandidateService
    {
        Task<IEnumerable<CandidateDto>> GetAllAsync();
        Task<CandidateDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateCandidateDto dto);
        Task UpdateAsync(int id, UpdateCandidateDto dto);
        Task DeleteAsync(int id);
    }
}
