using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public interface IOpportunityStatusRepository
    {
        Task<IEnumerable<OpportunityStatus>> GetAllStatusesAsync();
        Task<OpportunityStatus?> GetStatusByIdAsync(int id);
        Task<OpportunityStatus?> GetStatusByNameAsync(string statusName);
        Task<IEnumerable<OpportunityStatus>> GetActiveStatusesAsync();
        Task<OpportunityStatus> CreateStatusAsync(OpportunityStatus status);
        Task<OpportunityStatus> UpdateStatusAsync(OpportunityStatus status);
        Task<bool> DeleteStatusAsync(int id);
        Task<bool> StatusExistsAsync(int id);
        Task<bool> StatusNameExistsAsync(string statusName);
        Task<int> GetMaxDisplayOrderAsync();
    }
}