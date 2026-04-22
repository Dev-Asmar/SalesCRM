using Awc_Crm_Api.Models;
using System.Threading.Tasks;

namespace Awc_Crm_Api.Services
{
    public interface ILeadStageHelper
    {
        Task<bool> UpdateLeadStageAsync(long leadId, int? fromStageId, int toStageId, string? remarks, int movedById, int? opportunityStatusId);
    }
}
