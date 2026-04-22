using System;
using System.Threading.Tasks;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Services
{
    public class LeadStageHelper : ILeadStageHelper
    {
        private readonly ApplicationDbContext _context;

        public LeadStageHelper(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateLeadStageAsync(long leadId, int? fromStageId, int toStageId, string? remarks, int movedById, int? opportunityStatusId)
        {
            try
            {
                // Create history record
                var history = new LeadStageHistory
                {
                    LeadId = leadId,
                    FromStageId = fromStageId,
                    ToStageId = toStageId,
                    Remarks = remarks,
                    MovedById = movedById,
                    MovedAt = DateTime.UtcNow
                };

                _context.LeadStageHistories.Add(history);

                // Update lead's current stage
                var lead = await _context.LeadDetails.FindAsync(leadId);
                if (lead != null)
                {
                    lead.CurrentStageId = toStageId;
                    lead.UpdatedAt = DateTime.UtcNow;
                    lead.UpdatedById = movedById;
                    lead.OpportunityStatusId = opportunityStatusId;
                    _context.Entry(lead).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
