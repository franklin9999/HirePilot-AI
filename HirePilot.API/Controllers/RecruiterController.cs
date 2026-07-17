using HirePilot.Application.DTOs.Recruiters;
using HirePilot.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HirePilot.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecruiterController : ControllerBase
    {
        private readonly IRecruiterService _recruiterService;
        public RecruiterController(IRecruiterService recruiterService)
        {
            _recruiterService = recruiterService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var recruiters = await _recruiterService.GetAllAsync();
            return Ok(recruiters);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var recruiter = await _recruiterService.GetByIdAsync(id);
            if (recruiter == null)
                return NotFound();
            return Ok(recruiter);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateRecruiterDto dto)
        {
            await _recruiterService.AddAsync(dto);
            return Ok("Recruiter created successfully.");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRecruiterDto dto)
        {
            await _recruiterService.UpdateAsync(id, dto);
            return Ok("Recruiter updated successfully.");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _recruiterService.DeleteAsync(id);
            return Ok("Recruiter deleted successfully.");
        }
    }
}
