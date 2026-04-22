using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public interface IIndustryRepository
    {
        Task<IEnumerable<Industry>> GetAllIndustriesAsync();
        Task<Industry?> GetIndustryByIdAsync(int id);
        Task<Industry> CreateIndustryAsync(Industry industry);
        Task<Industry> UpdateIndustryAsync(Industry industry);
        Task<bool> DeleteIndustryAsync(int id);
        Task<bool> IndustryExistsAsync(int id);
        Task<bool> IndustryTypeExistsAsync(string industryType);
    }
}