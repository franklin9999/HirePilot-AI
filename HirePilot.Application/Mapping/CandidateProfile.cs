using AutoMapper;
using HirePilot.Application.DTOs.Candidates;
using HirePilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Mapping
{
    public class CandidateProfile : Profile
    {
        public CandidateProfile() {

            CreateMap<CreateCandidateDto, Candidate>();
            CreateMap<UpdateCandidateDto, Candidate>();
            CreateMap<Candidate, CandidateDto>().ReverseMap();
        }
    }
}
