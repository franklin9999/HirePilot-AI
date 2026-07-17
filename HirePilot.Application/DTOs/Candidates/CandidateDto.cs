using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.DTOs.Candidates
{
    public class CandidateDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string CurrentLocation { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string ResumeUrl { get; set; } = string.Empty;
    }
}
