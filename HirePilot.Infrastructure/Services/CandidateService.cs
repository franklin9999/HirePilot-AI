using AutoMapper;
using HirePilot.Application.DTOs.Candidates;
using HirePilot.Application.Interfaces;
using HirePilot.Application.Interfaces.Services;
using HirePilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Infrastructure.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IMapper _mapper;

        public CandidateService(ICandidateRepository candidateRepository, IMapper mapper)
        {
            _candidateRepository = candidateRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CandidateDto>> GetAllAsync()
        {
            var candidates = await _candidateRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CandidateDto>> (candidates);
        }

        public async Task<CandidateDto?> GetByIdAsync(int id)
        {
            var candidate = await _candidateRepository.GetByIdAsync(id);
            if (candidate == null)
            {
                return null;
            }
            return _mapper.Map<CandidateDto>(candidate);
        }
        public async Task CreateAsync(CreateCandidateDto dto)
        {
            var candidate = _mapper.Map<Candidate>(dto);
            candidate.CreatedOn = DateTime.UtcNow;
            candidate.UpdatedOn = DateTime.UtcNow;
            await _candidateRepository.AddAsync(candidate);
        }
        public async Task UpdateAsync(int id, UpdateCandidateDto dto)
        {
            var candidate = await _candidateRepository.GetByIdAsync(id);
            if (candidate == null)
            {
                throw new Exception("Candidate Not Found!!");
            }
                _mapper.Map(dto, candidate);
                candidate.UpdatedOn= DateTime.UtcNow;
                await _candidateRepository.UpdateAsync(candidate);
        }
        public async Task DeleteAsync(int id)
        {
            await _candidateRepository.DeleteAsync(id); 
        }
    }
}
