using AutoMapper;
using HirePilot.Application.DTOs.Recruiters;
using HirePilot.Application.Interfaces;
using HirePilot.Application.Interfaces.Services;
using HirePilot.Domain.Entities;
using HirePilot.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Infrastructure.Services
{
    public class RecruiterService : IRecruiterService
    {
        private readonly IRecruiterRepository _repository;
        private readonly IMapper _mapper;
        public RecruiterService(IRecruiterRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<RecruiterDto>> GetAllAsync()
        {
            var recruiters = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<RecruiterDto>>(recruiters);
        }
        public async Task<RecruiterDto?> GetByIdAsync(int id)
        {
            var recruiter = await _repository.GetByIdAsync(id);
            if (recruiter == null)
                return null;
            return _mapper.Map<RecruiterDto>(recruiter);
        }
        public async Task AddAsync(CreateRecruiterDto dto)
        {
            var recruiter = _mapper.Map<Recruiter>(dto);
            recruiter.CreatedOn = DateTime.UtcNow;
            recruiter.UpdatedOn = DateTime.UtcNow;
            await _repository.AddAsync(recruiter);
            
        }
        public async Task UpdateAsync(int id, UpdateRecruiterDto dto)
        {
            var recruiter = await _repository.GetByIdAsync(id);
            if (recruiter == null)
                throw new KeyNotFoundException("Recruiter not found.");
            _mapper.Map(dto, recruiter);
            recruiter.UpdatedOn = DateTime.UtcNow;
            await _repository.UpdateAsync(recruiter);
        }
        public async Task DeleteAsync(int id)
        {
            var recruiter = await _repository.GetByIdAsync(id);
            if (recruiter == null)
                throw new KeyNotFoundException("Recruiter not found.");
            await _repository.DeleteAsync(recruiter);
        }
    }
}
