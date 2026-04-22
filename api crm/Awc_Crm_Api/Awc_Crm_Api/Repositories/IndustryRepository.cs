using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public class IndustryRepository : IIndustryRepository
    {
        private readonly ApplicationDbContext _context;

        public IndustryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Industry>> GetAllIndustriesAsync()
        {
            return await _context.Set<Industry>()
                .Where(i => i.Active == true || i.Active == null)
                .OrderBy(i => i.IndustryType)
                .ToListAsync();
        }

        public async Task<Industry?> GetIndustryByIdAsync(int id)
        {
            return await _context.Set<Industry>()
                .FirstOrDefaultAsync(i => i.IndustryId == id && (i.Active == true || i.Active == null));
        }

        public async Task<Industry> CreateIndustryAsync(Industry industry)
        {
            industry.CreatedAt = DateTime.UtcNow;
            if (industry.Active == null)
                industry.Active = true;

            _context.Set<Industry>().Add(industry);
            await _context.SaveChangesAsync();

            return industry;
        }

        public async Task<Industry> UpdateIndustryAsync(Industry industry)
        {
            _context.Entry(industry).State = EntityState.Modified;
            _context.Entry(industry).Property(x => x.CreatedAt).IsModified = false;

            await _context.SaveChangesAsync();

            return industry;
        }

        public async Task<bool> DeleteIndustryAsync(int id)
        {
            var industry = await _context.Set<Industry>().FindAsync(id);
            if (industry == null)
                return false;

            // Soft delete
            industry.Active = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IndustryExistsAsync(int id)
        {
            return await _context.Set<Industry>()
                .AnyAsync(i => i.IndustryId == id && (i.Active == true || i.Active == null));
        }

        public async Task<bool> IndustryTypeExistsAsync(string industryType)
        {
            return await _context.Set<Industry>()
                .AnyAsync(i => i.IndustryType != null && i.IndustryType.ToLower() == industryType.ToLower()
                    && (i.Active == true || i.Active == null));
        }
    }
}