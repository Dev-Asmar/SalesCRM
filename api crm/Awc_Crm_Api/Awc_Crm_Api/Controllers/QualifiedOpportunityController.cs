using Awc_Crm_Api.Data;
using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Model;
using Awc_Crm_Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QualifiedOpportunityController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILeadStageHelper _leadStageHelper;

        public QualifiedOpportunityController(ApplicationDbContext context,ILeadStageHelper leadStageHelper)
        {
            _context = context;
            _leadStageHelper = leadStageHelper;
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingOpportunities()
        {
            try
            {
                // Using DecisionStatus.Pending constant for alignment
                var pendingOpportunities = await _context.QualifiedOpportunities
                    .Include(o => o.Status)
                    .Where(o => o.StatusId == DecisionStatus.Pending && o.IsActive)
                    .OrderByDescending(o => o.CreatedAt)
                    .Select(o => new
                    {
                        o.Id,
                        o.LeadId,
                        o.CompanyName,
                        o.ProjectName,
                        o.Comments,
                        o.StatusId,
                        StatusName = o.Status != null ? o.Status.DStatusName : "Pending",
                        o.CreatedAt,
                        o.CreatedBy
                    })
                    .ToListAsync();

                return Ok(new { Success = true, Data = pendingOpportunities });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }



        [HttpPost("review-decision-opportunity")]
        public async Task<IActionResult> ReviewDecision([FromBody] ReviewDecisionDto request)
        {
            if (request == null || request.LeadId <= 0 || string.IsNullOrWhiteSpace(request.Decision))
            {
                return BadRequest(new { Success = false, Message = "Invalid request" });
            }

            try
            {
                var normalizedDecision = request.Decision.Trim().ToLower();
                bool isApproved = normalizedDecision == "approved";
                bool isRejected = normalizedDecision == "rejected";
                bool isMissed = normalizedDecision == "missed";

                if (!isApproved && !isRejected && !isMissed)
                {
                    return BadRequest(new { Success = false, Message = "Decision must be Approved or Rejected" });
                }

                var lead = await _context.LeadDetails.FirstOrDefaultAsync(l => l.LeadId == request.LeadId);
                if (lead == null)
                {
                    return NotFound(new { Success = false, Message = "Lead not found" });
                }

                var opportunities = await _context.QualifiedOpportunities
                    .Where(q => q.LeadId == request.LeadId && q.StatusId == DecisionStatus.Pending && (q.IsActive == true || q.IsActive == null))
                    .OrderByDescending(q => q.Id)
                    .FirstOrDefaultAsync();

                if (opportunities == null)
                {
                    return NotFound(new { Success = false, Message = "Pending technical qualification not found" });
                }

                int toStageId = 0;
                int techStatusId = 0;

                if (isApproved)
                {
                    toStageId = 3; // Technical Qualified stage
                    techStatusId = DecisionStatus.Approved;
                    lead.TechQualifiedAt = DateTime.Now;

                    // Insert into QualifiedOpportunities ONLY on Approval
                    var qoutation = new QoutationStage
                    {
                        LeadId = lead.LeadId,
                        CompanyName = lead.CompanyName,
                        ProjectName = lead.ProjectName,
                        Comments = request.Comment,
                        StatusId = DecisionStatus.Pending, // Initial status is Pending for the next stage
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.UpdatedBy,
                        IsActive = true
                    };

                    _context.QoutationStages.Add(qoutation);
                }
                else if (isRejected)
                {
                    toStageId = 8; // Rejected/Lost stage
                    techStatusId = DecisionStatus.Rejected;
                }
                else if (isMissed) {
                    toStageId = 8; // Rejected/Lost stage
                    techStatusId = DecisionStatus.Rejected;
                    lead.OpportunityStatusId = 5;
                }

                // Update Qualification record
                opportunities.StatusId = techStatusId;
                if (!string.IsNullOrWhiteSpace(request.Comment))
                {
                    opportunities.Comments = request.Comment;
                }
                opportunities.UpdatedAt = DateTime.Now;
                opportunities.UpdatedBy = request.UpdatedBy;

                // Update Lead via Helper (this handles history and stage update)
                int fromStageId = lead.CurrentStageId;
                var helperResult = await _leadStageHelper.UpdateLeadStageAsync(
                    request.LeadId,
                    fromStageId,
                    toStageId,
                    request.Comment ?? $"Technical review: {request.Decision}",
                    request.UpdatedBy ?? 1, // Default to 1 if not provided
                    lead.OpportunityStatusId
                );

                if (!helperResult)
                {
                    return StatusCode(500, new { Success = false, Message = "Failed to update lead stage history" });
                }

                await _context.SaveChangesAsync();

                return Ok(new { Success = true, Message = $"Technical qualification {normalizedDecision} successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
