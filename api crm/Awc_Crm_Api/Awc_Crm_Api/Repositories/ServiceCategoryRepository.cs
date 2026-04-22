using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public class ServiceCategoryRepository : IServiceCategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceCategory>> GetAllServiceCategoriesAsync()
        {
            return await _context.ServiceCategories
                .Where(c => c.Active == true || c.Active == null)
                .ToListAsync();
        }

        public async Task<ServiceCategory?> GetServiceCategoryByIdAsync(int id)
        {
            return await _context.Set<ServiceCategory>()
                .FirstOrDefaultAsync(c => c.Id == id && (c.Active == true || c.Active == null));
        }

        public async Task<ServiceCategory> CreateServiceCategoryAsync(ServiceCategory serviceCategory)
        {
            serviceCategory.CreatedAt = DateTime.UtcNow;
            if (serviceCategory.Active == null)
                serviceCategory.Active = true;

            _context.Set<ServiceCategory>().Add(serviceCategory);
            await _context.SaveChangesAsync();

            return serviceCategory;
        }

        public async Task<ServiceCategory> UpdateServiceCategoryAsync(ServiceCategory serviceCategory)
        {
            _context.Entry(serviceCategory).State = EntityState.Modified;
            _context.Entry(serviceCategory).Property(x => x.CreatedAt).IsModified = false;

            await _context.SaveChangesAsync();

            return serviceCategory;
        }

        public async Task<bool> DeleteServiceCategoryAsync(int id)
        {
            var serviceCategory = await _context.Set<ServiceCategory>().FindAsync(id);
            if (serviceCategory == null)
                return false;

            serviceCategory.Active = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ServiceCategoryExistsAsync(int id)
        {
            return await _context.Set<ServiceCategory>()
                .AnyAsync(c => c.Id == id && (c.Active == true || c.Active == null));
        }

        public async Task<bool> ServiceCategoryNameExistsAsync(string categoryName)
        {
            return await _context.Set<ServiceCategory>()
                .AnyAsync(c => c.ProjectTypeName != null && c.ProjectTypeName.ToLower() == categoryName.ToLower()
                    && (c.Active == true || c.Active == null));
        }
    }
}