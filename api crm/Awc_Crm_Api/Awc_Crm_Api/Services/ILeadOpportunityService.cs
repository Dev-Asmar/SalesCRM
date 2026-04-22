using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Services
{
    public interface ILeadOpportunityService
    {
        Task<LeadOpportunityResponse> CreateLeadOpportunityAsync(LeadOpportunityRequest request);
        Task<LeadOpportunityResponse> CreateSimpleLeadAsync(SimpleLeadRequest request);
    }
}