using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public class ProductMasterRepository : IProductMasterRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductMasterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductMaster>> GetAllProductsAsync()
        {
            return await _context.Set<ProductMaster>()
                .Where(p => p.Active == true || p.Active == null)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<ProductMaster?> GetProductByIdAsync(int id)
        {
            return await _context.Set<ProductMaster>()
                .FirstOrDefaultAsync(p => p.ProductId == id && (p.Active == true || p.Active == null));
        }

        public async Task<ProductMaster> CreateProductAsync(ProductMaster product)
        {
            product.CreatedAt = DateTime.UtcNow;
            if (product.Active == null)
                product.Active = true;

            _context.Set<ProductMaster>().Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<ProductMaster> UpdateProductAsync(ProductMaster product)
        {
            _context.Entry(product).State = EntityState.Modified;
            _context.Entry(product).Property(x => x.CreatedAt).IsModified = false;

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Set<ProductMaster>().FindAsync(id);
            if (product == null)
                return false;

            // Soft delete
            product.Active = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _context.Set<ProductMaster>()
                .AnyAsync(p => p.ProductId == id && (p.Active == true || p.Active == null));
        }
    }
}