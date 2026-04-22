using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Awc_Crm_Api.Data;
using Microsoft.EntityFrameworkCore;
namespace Awc_Crm_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DahboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public DahboardController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            try
            {
                var totalLeads = await _context.LeadDetails.CountAsync();
                var technicalQualified = await _context.QualifyLeadBants.CountAsync();
                var totalQualifiedOpportunities = await _context.QualifiedOpportunities.CountAsync();
                //double totalRevanueOpportunity = await _context.LeadDetails.Sum(x => x.QuotationAmount);
                var dashboardData = new
                {
                    TotalLeads = totalLeads,
                    TechnicalQualified= technicalQualified,
                    TotalQualifiedOpportunities = totalQualifiedOpportunities
                    //TotalClosedDeals = totalClosedDeals
                };
                return Ok(dashboardData);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(500, "An error occurred while fetching dashboard data.");
            }
        }
    }
}
