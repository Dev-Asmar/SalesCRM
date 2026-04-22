using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Model;

namespace Awc_Crm_Api.Repositories
{
    public interface IBantAnalysis
    {
        Task<ApiResponse> SaveLeadBantAsync(SaveLeadBantRequest request);
    }
}
