using HirePilot.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Domain.Entities
{
    public class Candidate : BaseEntity 
    {
        public string FirstName { get; set; } = string.Empty; //instead og leaving null we initialize string.Empty. This avoids NullReferenceException
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string CurrentLocation { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string ResumeUrl { get; set; } = string.Empty;
    }
}
