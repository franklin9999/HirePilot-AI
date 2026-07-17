using FluentValidation;
using HirePilot.Application.DTOs.Recruiters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Validators.Recruiter
{
    public class UpdateRecruiterDtoValidator : AbstractValidator<UpdateRecruiterDto>
    {
        public UpdateRecruiterDtoValidator()
        {
            RuleFor(x => x.CompanyName)
           .NotEmpty().WithMessage("Company Name is required.");
            RuleFor(x => x.RecruiterName)
                .NotEmpty().WithMessage("Recruiter Name is required.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone Number is required.");
            RuleFor(x => x.Designation)
                .NotEmpty().WithMessage("Designation is required.");
            RuleFor(x => x.CompanyLocation)
                .NotEmpty().WithMessage("Company Location is required.");
        }
    }
}
