using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public class SubProductRepository : ISubProductRepository
    {
        private readonly ApplicationDbContext _context;

        public SubProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubProduct>> GetAllSubProductsAsync()
        {
            return await _context.Set<SubProduct>()
                .Where(s => s.Active == true || s.Active == null)
                .OrderBy(s => s.SubProductName)
                .ToListAsync();
        }

        public async Task<SubProduct?> GetSubProductByIdAsync(int id)
        {
            return await _context.Set<SubProduct>()
                .FirstOrDefaultAsync(s => s.SubProductId == id && (s.Active == true || s.Active == null));
        }

        public async Task<IEnumerable<SubProduct>> GetSubProductsByProductIdAsync(int productId)
        {
            return await _context.Set<SubProduct>()
                .Where(s => s.ProductId == productId && (s.Active == true || s.Active == null))
                .OrderBy(s => s.SubProductName)
                .ToListAsync();
        }

        public async Task<SubProduct> CreateSubProductAsync(SubProduct subProduct)
        {
            subProduct.CreatedAt = DateTime.UtcNow;
            if (subProduct.Active == null)
                subProduct.Active = true;

            _context.Set<SubProduct>().Add(subProduct);
            await _context.SaveChangesAsync();

            return subProduct;
        }

        public async Task<SubProduct> UpdateSubProductAsync(SubProduct subProduct)
        {
            _context.Entry(subProduct).State = EntityState.Modified;
            _context.Entry(subProduct).Property(x => x.CreatedAt).IsModified = false;

            await _context.SaveChangesAsync();

            return subProduct;
        }

        public async Task<bool> DeleteSubProductAsync(int id)
        {
            var subProduct = await _context.Set<SubProduct>().FindAsync(id);
            if (subProduct == null)
                return false;

            // Soft delete
            subProduct.Active = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SubProductExistsAsync(int id)
        {
            return await _context.Set<SubProduct>()
                .AnyAsync(s => s.SubProductId == id && (s.Active == true || s.Active == null));
        }
    }
}