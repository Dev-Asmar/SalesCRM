using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.DTOs;

namespace Awc_Crm_Api.Services
{
    public interface IApiService
    {
        Task<List<ServiceCategoryDto>> GetServiceCategoriesAsync();
    }
}