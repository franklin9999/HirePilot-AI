using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Application.DTOs.Recruiters
{
    public class RecruiterDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string RecruiterName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string CompanyLocation { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
