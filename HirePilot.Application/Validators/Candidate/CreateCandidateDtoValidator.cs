using FluentValidation;
using HirePilot.Application.DTOs.Candidates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.Validators.Candidate
{
    public class CreateCandidateDtoValidator : AbstractValidator<CreateCandidateDto>
    {
        public CreateCandidateDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(50);
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required.")
                .MaximumLength(50);
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone Number is required.");
            RuleFor(x => x.YearsOfExperience)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Experience cannot be negative.");
            RuleFor(x => x.CurrentLocation)
                .NotEmpty().WithMessage("Current Location is required.");
            RuleFor(x => x.Skills)
                .NotEmpty().WithMessage("Skills are required.");
        }
    }
}
