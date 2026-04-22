using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public interface IServiceCategoryRepository
    {
        Task<IEnumerable<ServiceCategory>> GetAllServiceCategoriesAsync();
        Task<ServiceCategory?> GetServiceCategoryByIdAsync(int id);
        Task<ServiceCategory> CreateServiceCategoryAsync(ServiceCategory serviceCategory);
        Task<ServiceCategory> UpdateServiceCategoryAsync(ServiceCategory serviceCategory);
        Task<bool> DeleteServiceCategoryAsync(int id);
        Task<bool> ServiceCategoryExistsAsync(int id);
        Task<bool> ServiceCategoryNameExistsAsync(string categoryName);
    }
}