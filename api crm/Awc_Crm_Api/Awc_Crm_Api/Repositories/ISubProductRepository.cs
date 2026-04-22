using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public interface ISubProductRepository
    {
        Task<IEnumerable<SubProduct>> GetAllSubProductsAsync();
        Task<SubProduct?> GetSubProductByIdAsync(int id);
        Task<IEnumerable<SubProduct>> GetSubProductsByProductIdAsync(int productId);
        Task<SubProduct> CreateSubProductAsync(SubProduct subProduct);
        Task<SubProduct> UpdateSubProductAsync(SubProduct subProduct);
        Task<bool> DeleteSubProductAsync(int id);
        Task<bool> SubProductExistsAsync(int id);
    }
}