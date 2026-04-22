using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Awc_Crm_Api.Data;
using Awc_Crm_Api.Model;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.Repositories;
using Awc_Crm_Api.DTOs;

namespace Awc_Crm_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Produces("application/json")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadRepository _leadRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<LeadsController> _logger;
        private readonly ApplicationDbContext _context;

        public LeadsController(
            ILeadRepository leadRepository,
            IMapper mapper,
            ILogger<LeadsController> logger,
            ApplicationDbContext context)
        {
            _leadRepository = leadRepository;
            _mapper = mapper;
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeadDetailDto>>> GetAllLeads()
        {
            try
            {
                var leads = await _leadRepository.GetAllLeadsAsync();
                var leadDtos = _mapper.Map<IEnumerable<LeadDetailDto>>(leads);
                return Ok(leadDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all leads");
                return StatusCode(500, "An error occurred while retrieving leads");
            }
        }

        [HttpGet("GetLeads")]
        public async Task<IActionResult> GetAllLeads([FromQuery] long? leadId)
        {
            var result = await _leadRepository.GetAllLeadsAsync(leadId);
            return Ok(result);
        }

        [HttpGet("get-lead-byid/{id}")]
        public async Task<ActionResult<LeadDetailDto>> GetLeadById(int id)
        {
            try
            {
                var lead = await _leadRepository.GetLeadByIdAsync(id);
                if (lead == null)
                {
                    return NotFound($"Lead with ID {id} not found");
                }

                var leadDto = _mapper.Map<LeadDetailDto>(lead);
                return Ok(leadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting lead with ID: {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the lead");
            }
        }

        [HttpPost("create-new-lead")]
        public async Task<ActionResult<LeadDetailDto>> CreateLead([FromBody] CreateLeadDto createLeadDto)
        {

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var lead = _mapper.Map<LeadDetail>(createLeadDto);
                var createdLead = await _leadRepository.CreateLeadAsync(lead);

                await HandleStageAndDependentEntriesAsync(
                    createdLead,
                    createLeadDto.ProjectTypeId,
                    createLeadDto.BANTRequired,
                    createLeadDto.CreatedById,
                    createLeadDto.Remarks);

                var leadDto = _mapper.Map<LeadDetailDto>(createdLead);

                return CreatedAtAction(nameof(GetLeadById), new { id = leadDto.LeadId }, leadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating lead");
                return StatusCode(500, "An error occurred while creating the lead");
            }
        }

        [HttpPut("Update-lead-details")]
        public async Task<ActionResult<LeadDetailDto>> UpdateLead(UpdateLeadDto updateLeadDto)
        {
            long id = updateLeadDto.LeadId;
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingLead = await _leadRepository.GetLeadByIdAsync(id);
                if (existingLead == null)
                {
                    return NotFound($"Lead with ID {id} not found");
                }

                _mapper.Map(updateLeadDto, existingLead);
                var updatedLead = await _leadRepository.UpdateLeadAsync(existingLead);

                await HandleStageAndDependentEntriesAsync(
                    updatedLead,
                    updateLeadDto.ProjectTypeId,
                    updateLeadDto.BANTRequired,
                    updateLeadDto.UpdatedById,
                    updateLeadDto.Remarks);

                var leadDto = _mapper.Map<LeadDetailDto>(updatedLead);

                return Ok(leadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating lead with ID: {Id}", id);
                return StatusCode(500, "An error occurred while updating the lead");
            }
        }

        [HttpDelete("DeleteExistingLead/{id}")]
        public async Task<IActionResult> DeleteLead(long id)
        {
            try
            {
                var existingLead =  await _leadRepository.GetAllLeadsAsync(id);
                if (existingLead == null)
                {
                    return NotFound($"Lead with ID {id} not found");
                }

                var result = await _leadRepository.DeleteLeadAsync(id);
                if (!result)
                {
                    return StatusCode(500, "Error deleting the lead");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting lead with ID: {Id}", id);
                return StatusCode(500, "An error occurred while deleting the lead");
            }
        }

        private async Task HandleStageAndDependentEntriesAsync(
            LeadDetail lead,
            int? projectTypeId,
            bool? bantRequired,
            int? actionByUserId,
            string? remarks)
        {
            if (lead == null || projectTypeId == null || bantRequired != false)
            {
                return;
            }

            var targetStageId = projectTypeId == 2 ? 2 : projectTypeId == 1 ? 3 : (int?)null;
            if (targetStageId == null)
            {
                return;
            }

            var fromStageId = lead.CurrentStageId;
            var userId = actionByUserId ?? 1;
            var now = DateTime.UtcNow;

            if (projectTypeId == 2)
            {
                var bantExists = await _context.QualifyLeadBants
                    .AnyAsync(x => x.LeadId == lead.LeadId && (x.IsActive == true || x.IsActive == null));

                if (!bantExists)
                {
                    _context.QualifyLeadBants.Add(new QualifyLeadBant
                    {
                        LeadId = lead.LeadId,
                        CompanyName = lead.CompanyName,
                        ProjectName = lead.ProjectName,
                        SalesStatus = "Pending",
                        Comments = remarks,
                        CreatedAt = now,
                        CreatedBy = userId,
                        IsActive = true,
                        TechStatusId = DecisionStatus.Pending
                    });
                }
            }
            else if (projectTypeId == 1)
            {
                var oppExists = await _context.QualifiedOpportunities
                    .AnyAsync(x => x.LeadId == lead.LeadId && x.IsActive);

                if (!oppExists)
                {
                    _context.QualifiedOpportunities.Add(new QualifiedOpportunity
                    {
                        LeadId = lead.LeadId,
                        CompanyName = lead.CompanyName,
                        ProjectName = lead.ProjectName,
                        Comments = remarks,
                        StatusId = DecisionStatus.Pending,
                        CreatedAt = now,
                        CreatedBy = userId,
                        IsActive = true
                    });
                }
            }

            if (fromStageId != targetStageId.Value)
            {
                _context.LeadStageHistories.Add(new LeadStageHistory
                {
                    LeadId = lead.LeadId,
                    FromStageId = fromStageId,
                    ToStageId = targetStageId.Value,
                    Remarks = remarks,
                    MovedById = userId,
                    MovedAt = now
                });
            }

            lead.CurrentStageId = targetStageId.Value;
            lead.UpdatedAt = now;
            lead.UpdatedById = userId;

            _context.Entry(lead).State = EntityState.Modified;
            _context.Entry(lead).Property(x => x.CreatedAt).IsModified = false;
            _context.Entry(lead).Property(x => x.CreatedById).IsModified = false;

            await _context.SaveChangesAsync();
        }
        
       
    }
}