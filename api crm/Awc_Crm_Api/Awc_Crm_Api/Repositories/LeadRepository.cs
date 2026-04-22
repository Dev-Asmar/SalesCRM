using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.DTOs;

namespace Awc_Crm_Api.Repositories
{
    public class LeadRepository : ILeadRepository
    {
        private readonly ApplicationDbContext _context;

        public LeadRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LeadDetail>> GetAllLeadsAsync()
        {
            return await _context.LeadDetails
                .Where(l => l.IsActive == true || l.IsActive == null)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }




        public async Task<LeadDetail?> GetLeadByIdAsync(long id)
        {
            return await _context.LeadDetails
                .FirstOrDefaultAsync(l => l.LeadId == id);
        }

        public async Task<List<GetLeadResponseDto>> GetAllLeadsAsync(long? leadId)
        {
            var data = await _context.Set<GetLeadResponseDto>()
                .FromSqlRaw("EXEC sp_GetAllLeads @LeadId = {0}", leadId)
                .AsNoTracking()
                .ToListAsync();

            return data;
        }
        public async Task<LeadDetail> CreateLeadAsync(LeadDetail lead)
        {
            lead.CreatedAt = DateTime.UtcNow;
            lead.IsActive = true;
            lead.CurrentStageId = 1;
            _context.LeadDetails.Add(lead);
            await _context.SaveChangesAsync();
            return lead;
        }

        public async Task<LeadDetail> UpdateLeadAsync(LeadDetail lead)
        {
            lead.UpdatedAt = DateTime.UtcNow;

            _context.Entry(lead).State = EntityState.Modified;
            _context.Entry(lead).Property(x => x.CreatedAt).IsModified = false;
            _context.Entry(lead).Property(x => x.CreatedById).IsModified = false;

            await _context.SaveChangesAsync();

            return lead;
        }

        public async Task<bool> DeleteLeadAsync(long id)
        {
            try
            {
                var lead = await _context.LeadDetails.FirstOrDefaultAsync(l => l.LeadId == id);
                if (lead == null)
                    return false;

                lead.IsActive = false;
                lead.UpdatedAt = DateTime.UtcNow;
                lead.UpdatedById = 2;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
            
            return true;
        }

        public async Task<bool> LeadExistsAsync(long id)  // Changed to long
        {
            return await _context.LeadDetails
                .AnyAsync(l => l.LeadId == id && (l.IsActive == true || l.IsActive == null));
        }


    }
}