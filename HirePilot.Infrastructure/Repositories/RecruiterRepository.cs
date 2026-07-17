using HirePilot.Application.Interfaces;
using HirePilot.Domain.Entities;
using HirePilot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HirePilot.Infrastructure.Repositories
{
    public class RecruiterRepository : IRecruiterRepository
    {
        private readonly ApplicationDbContext _context;
        public RecruiterRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Recruiter>> GetAllAsync()
        {
            return await _context.Recruiters.ToListAsync();
        }
        public async Task<Recruiter?> GetByIdAsync(int id)
        {
            return await _context.Recruiters.FindAsync(id);
        }
        public async Task AddAsync(Recruiter recruiter)
        {
            await _context.Recruiters.AddAsync(recruiter);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Recruiter recruiter)
        {
            _context.Recruiters.Update(recruiter);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Recruiter recruiter)
        {
            _context.Recruiters.Remove(recruiter);
            await _context.SaveChangesAsync();
        }
    }
}
