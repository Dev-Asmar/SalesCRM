using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Repositories
{
    public class ServiceTypeRepository : IServiceTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceType>> GetAllServiceTypesAsync()
        {
            return await _context.Set<ServiceType>()
                .Where(s => s.Active == true || s.Active == null)
                .ToListAsync();
        }

        public async Task<ServiceType?> GetServiceTypeByIdAsync(int id)
        {
            return await _context.Set<ServiceType>()
                .FirstOrDefaultAsync(s => s.Id == id && (s.Active == true || s.Active == null));
        }

        public async Task<ServiceType> CreateServiceTypeAsync(ServiceType serviceType)
        {
            serviceType.CreatedAt = DateTime.UtcNow;
            if (serviceType.Active == null)
                serviceType.Active = true;

            _context.Set<ServiceType>().Add(serviceType);
            await _context.SaveChangesAsync();

            return serviceType;
        }

        public async Task<ServiceType> UpdateServiceTypeAsync(ServiceType serviceType)
        {
            _context.Entry(serviceType).State = EntityState.Modified;
            _context.Entry(serviceType).Property(x => x.CreatedAt).IsModified = false;

            await _context.SaveChangesAsync();

            return serviceType;
        }

        public async Task<bool> DeleteServiceTypeAsync(int id)
        {
            var serviceType = await _context.Set<ServiceType>().FindAsync(id);
            if (serviceType == null)
                return false;

            serviceType.Active = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ServiceTypeExistsAsync(int id)
        {
            return await _context.Set<ServiceType>()
                .AnyAsync(s => s.Id == id && (s.Active == true || s.Active == null));
        }

        public async Task<bool> ServiceNameExistsAsync(string serviceName)
        {
            return await _context.Set<ServiceType>()
                .AnyAsync(s => s.TypeName != null && s.TypeName.ToLower() == serviceName.ToLower()
                    && (s.Active == true || s.Active == null));
        }
    }
}