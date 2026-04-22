using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.DTOs;

namespace Awc_Crm_Api.Repositories
{
    public interface ILeadRepository
    {
        Task<IEnumerable<LeadDetail>> GetAllLeadsAsync();

        Task<LeadDetail?> GetLeadByIdAsync(long id);

        Task<LeadDetail> CreateLeadAsync(LeadDetail lead);
       Task<LeadDetail> UpdateLeadAsync(LeadDetail lead);
      // Task<LeadDetail> UpdateLeadAsync(LeadDetail existingLead, UpdateLeadDto updateLeadDto)
        Task<bool> DeleteLeadAsync(long id);  
        Task<bool> LeadExistsAsync(long id);  // Changed int to long
        Task<List<GetLeadResponseDto>> GetAllLeadsAsync(long? leadId);
    }
}