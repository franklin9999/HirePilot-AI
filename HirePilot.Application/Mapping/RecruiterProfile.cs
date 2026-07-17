using AutoMapper;
using HirePilot.Application.DTOs.Recruiters;
using HirePilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Mapping
{
    public class RecruiterProfile : Profile
    {
        public RecruiterProfile()
        {
            CreateMap<Recruiter, RecruiterDto>().ReverseMap();
            CreateMap<CreateRecruiterDto, Recruiter>();
            CreateMap<UpdateRecruiterDto, Recruiter>();
        }
    }
}
