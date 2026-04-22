using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.Services;

namespace Awc_Crm_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LeadOpportunityController : ControllerBase
    {
        private readonly ILeadOpportunityService _leadOpportunityService;
        private readonly ILogger<LeadOpportunityController> _logger;

        public LeadOpportunityController(
            ILeadOpportunityService leadOpportunityService,
            ILogger<LeadOpportunityController> logger)
        {
            _leadOpportunityService = leadOpportunityService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new lead with complete details matching your table structure
        /// </summary>
        [HttpPost("create")]
        public async Task<ActionResult<LeadOpportunityResponse>> CreateLeadOpportunity([FromBody] LeadOpportunityRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _leadOpportunityService.CreateLeadOpportunityAsync(request);

                if (response.Success)
                {
                    return Ok(response);
                }

                return StatusCode(500, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateLeadOpportunity endpoint");
                return StatusCode(500, new LeadOpportunityResponse
                {
                    Success = false,
                    Message = $"Internal error: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Simple endpoint for testing - matches your previous requests
        /// </summary>
        [HttpPost("simple")]
        public async Task<ActionResult<LeadOpportunityResponse>> CreateSimpleLead([FromBody] SimpleLeadRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _leadOpportunityService.CreateSimpleLeadAsync(request);

                if (response.Success)
                {
                    return Ok(response);
                }

                return StatusCode(500, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in simple endpoint");
                return StatusCode(500, new LeadOpportunityResponse
                {
                    Success = false,
                    Message = $"Internal error: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Health check
        /// </summary>
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                status = "API is running",
                timestamp = DateTime.UtcNow,
                table = "TBL_LEADDETAILS"
            });
        }
    }
}