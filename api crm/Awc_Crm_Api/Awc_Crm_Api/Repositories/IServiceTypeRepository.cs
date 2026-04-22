using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public interface IServiceTypeRepository
    {
        Task<IEnumerable<ServiceType>> GetAllServiceTypesAsync();
        Task<ServiceType?> GetServiceTypeByIdAsync(int id);
        Task<ServiceType> CreateServiceTypeAsync(ServiceType serviceType);
        Task<ServiceType> UpdateServiceTypeAsync(ServiceType serviceType);
        Task<bool> DeleteServiceTypeAsync(int id);
        Task<bool> ServiceTypeExistsAsync(int id);
        Task<bool> ServiceNameExistsAsync(string serviceName);
    }
}