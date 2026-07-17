using HirePilot.Application.DTOs.Candidates;
using HirePilot.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HirePilot.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly ICandidateService _candidateService;
        public CandidateController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var candidates = await _candidateService.GetAllAsync();
            return Ok(candidates);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var candidates = await _candidateService.GetByIdAsync(id);
            if (candidates == null)
                return NotFound();
            return Ok(candidates);

        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCandidateDto dto)
        {
            //throw new Exception("Test exception from Controller"); //for testing
            await _candidateService.CreateAsync(dto);
            return Ok("Candidate created successfully.");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCandidateDto dto)
        {
            await _candidateService.UpdateAsync(id, dto);
            return Ok("Candidate updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _candidateService.DeleteAsync(id);
            return Ok("Candidate deleted successfully.");
        }
    }
}
