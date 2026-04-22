using System.Collections.Generic;
using System.Threading.Tasks;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public interface IProductMasterRepository
    {
        Task<IEnumerable<ProductMaster>> GetAllProductsAsync();
        Task<ProductMaster?> GetProductByIdAsync(int id);
        Task<ProductMaster> CreateProductAsync(ProductMaster product);
        Task<ProductMaster> UpdateProductAsync(ProductMaster product);
        Task<bool> DeleteProductAsync(int id);
        Task<bool> ProductExistsAsync(int id);
    }
}