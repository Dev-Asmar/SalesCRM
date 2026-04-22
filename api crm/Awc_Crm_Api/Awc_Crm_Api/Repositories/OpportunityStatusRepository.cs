using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public class OpportunityStatusRepository : IOpportunityStatusRepository
    {
        private readonly ApplicationDbContext _context;

        public OpportunityStatusRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OpportunityStatus>> GetAllStatusesAsync()
        {
            return await _context.Set<OpportunityStatus>()
                .Where(s => s.Active == true || s.Active == null)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.StatusName)
                .ToListAsync();
        }

        public async Task<IEnumerable<OpportunityStatus>> GetActiveStatusesAsync()
        {
            return await _context.Set<OpportunityStatus>()
                .Where(s => s.Active == true)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.StatusName)
                .ToListAsync();
        }

        public async Task<OpportunityStatus?> GetStatusByIdAsync(int id)
        {
            return await _context.Set<OpportunityStatus>()
                .FirstOrDefaultAsync(s => s.StatusId == id && (s.Active == true || s.Active == null));
        }

        public async Task<OpportunityStatus?> GetStatusByNameAsync(string statusName)
        {
            return await _context.Set<OpportunityStatus>()
                .FirstOrDefaultAsync(s => s.StatusName != null &&
                    s.StatusName.ToLower() == statusName.ToLower() &&
                    (s.Active == true || s.Active == null));
        }

        public async Task<OpportunityStatus> CreateStatusAsync(OpportunityStatus status)
        {
            status.CreatedAt = DateTime.UtcNow;

            // Set default display order if not provided
            if (!status.DisplayOrder.HasValue)
            {
                status.DisplayOrder = await GetMaxDisplayOrderAsync() + 1;
            }

            if (status.Active == null)
                status.Active = true;

            _context.Set<OpportunityStatus>().Add(status);
            await _context.SaveChangesAsync();

            return status;
        }

        public async Task<OpportunityStatus> UpdateStatusAsync(OpportunityStatus status)
        {
            status.UpdatedAt = DateTime.UtcNow;

            _context.Entry(status).State = EntityState.Modified;
            _context.Entry(status).Property(x => x.CreatedAt).IsModified = false;
            _context.Entry(status).Property(x => x.CreatedById).IsModified = false;

            await _context.SaveChangesAsync();

            return status;
        }

        public async Task<bool> DeleteStatusAsync(int id)
        {
            var status = await _context.Set<OpportunityStatus>().FindAsync(id);
            if (status == null)
                return false;

            // Soft delete
            status.Active = false;
            status.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> StatusExistsAsync(int id)
        {
            return await _context.Set<OpportunityStatus>()
                .AnyAsync(s => s.StatusId == id && (s.Active == true || s.Active == null));
        }

        public async Task<bool> StatusNameExistsAsync(string statusName)
        {
            return await _context.Set<OpportunityStatus>()
                .AnyAsync(s => s.StatusName != null &&
                    s.StatusName.ToLower() == statusName.ToLower() &&
                    (s.Active == true || s.Active == null));
        }

        public async Task<int> GetMaxDisplayOrderAsync()
        {
            if (await _context.Set<OpportunityStatus>().AnyAsync())
            {
                return await _context.Set<OpportunityStatus>()
                    .MaxAsync(s => (int?)s.DisplayOrder) ?? 0;
            }
            return 0;
        }
    }
}