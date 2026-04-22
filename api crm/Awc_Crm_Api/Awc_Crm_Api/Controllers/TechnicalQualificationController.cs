using Awc_Crm_Api.Data;
using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Model;
using Awc_Crm_Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicalQualificationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILeadStageHelper _leadStageHelper;
        public TechnicalQualificationController(ApplicationDbContext context, ILeadStageHelper leadStageHelper)
        {
            _context = context;
            _leadStageHelper = leadStageHelper;
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingQualifications()
        {
            try
            {
                var pendingLeads = await _context.PendingQualificationResponses
    .FromSqlRaw($@"
        SELECT 
            q.LEAD_ID AS LeadId,
            q.COMPANY_NAME AS CompanyName,
            l.PROJECT_NAME AS ProjectName,
            CAST((
                COALESCE(CAST(q.BUDGET_SCORE AS decimal(10,2)), 0) +
                COALESCE(CAST(q.AUTHORITY_SCORE AS decimal(10,2)), 0) +
                COALESCE(CAST(q.NEED_SCORE AS decimal(10,2)), 0) +
                COALESCE(CAST(q.TIMELINE_SCORE AS decimal(10,2)), 0)
            ) / 4.0 AS decimal(10,2)) AS AvgBantScore,
            q.SALES_STATUS AS SalesStatus,
            d.D_STATUS_NAME AS TechStatus,
            q.COMMENTS AS Comments,
            u.USERFULLNAME AS CreatedByUserName
        FROM TBL_QUALIFY_LEAD_BANT q
        LEFT JOIN TBL_LEADDETAILS l ON l.LEAD_ID = q.LEAD_ID
        LEFT JOIN USERDETAILS u ON u.USERID = l.CREATED_BY_ID
        LEFT JOIN Decision_STATUS_MASTER d ON d.D_STATUS_ID = q.TECH_STATUS_ID
        WHERE q.TECH_STATUS_ID = {DecisionStatus.Pending} 
          AND (q.IS_ACTIVE = 1 OR q.IS_ACTIVE IS NULL)")
    .ToListAsync();

                return Ok(new { Success = true, Data = pendingLeads });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }



        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateTechStatus([FromBody] UpdateTechStatusDto updateDto)
        {
            if (updateDto == null) return BadRequest("Invalid request");

            try
            {
                var qualification = await _context.QualifyLeadBants.FindAsync(updateDto.Id);

                if (qualification == null)
                {
                    return NotFound(new { Success = false, Message = "Record not found" });
                }

                // TechStatus in UpdateTechStatusDto is int
                qualification.TechStatusId = updateDto.TechStatus;
                
                qualification.Comments = updateDto.Comments ?? qualification.Comments;
                qualification.UpdatedBy = updateDto.UpdatedBy;
                qualification.UpdatedAt = DateTime.Now;

                _context.Entry(qualification).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new { Success = true, Message = "Technical status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("review-decision")]
        public async Task<IActionResult> ReviewDecision([FromBody] TechnicalReviewDecisionDto request)
        {
            if (request == null || request.LeadId <= 0 || string.IsNullOrWhiteSpace(request.Decision))
            {
                return BadRequest(new { Success = false, Message = "Invalid request" });
            }

            try
            {
                var normalizedDecision = request.Decision.Trim().ToLower();
                bool isApproved = normalizedDecision == "approved" || normalizedDecision == "approval" || normalizedDecision == "approve";
                bool isRejected = normalizedDecision == "rejected" || normalizedDecision == "reject";

                if (!isApproved && !isRejected)
                {
                    return BadRequest(new { Success = false, Message = "Decision must be Approved or Rejected" });
                }

                var lead = await _context.LeadDetails.FirstOrDefaultAsync(l => l.LeadId == request.LeadId);
                if (lead == null)
                {
                    return NotFound(new { Success = false, Message = "Lead not found" });
                }

                var qualification = await _context.QualifyLeadBants
                    .Where(q => q.LeadId == request.LeadId && q.TechStatusId == DecisionStatus.Pending && (q.IsActive == true || q.IsActive == null))
                    .OrderByDescending(q => q.Id)
                    .FirstOrDefaultAsync();

                if (qualification == null)
                {
                    return NotFound(new { Success = false, Message = "Pending technical qualification not found" });
                }

                int toStageId;
                int techStatusId;

                if (isApproved)
                {
                    toStageId = 3; // Technical Qualified stage
                    techStatusId = DecisionStatus.Approved;
                    lead.TechQualifiedAt = DateTime.Now;

                    // Insert into QualifiedOpportunities ONLY on Approval
                    var qualifiedOpp = new QualifiedOpportunity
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

                    _context.QualifiedOpportunities.Add(qualifiedOpp);
                }
                else
                {
                    toStageId = 8; // Rejected/Lost stage
                    techStatusId = DecisionStatus.Rejected;
                }

                // Update Qualification record
                qualification.TechStatusId = techStatusId;
                if (!string.IsNullOrWhiteSpace(request.Comment))
                {
                    qualification.Comments = request.Comment;
                }
                qualification.UpdatedAt = DateTime.Now;
                qualification.UpdatedBy = request.UpdatedBy;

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
