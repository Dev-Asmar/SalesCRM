using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.Repositories;
using Awc_Crm_Api.DTOs;

namespace Awc_Crm_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OpportunityStatusController : ControllerBase
    {
        private readonly IOpportunityStatusRepository _statusRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<OpportunityStatusController> _logger;

        public OpportunityStatusController(
            IOpportunityStatusRepository statusRepository,
            IMapper mapper,
            ILogger<OpportunityStatusController> logger)
        {
            _statusRepository = statusRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all opportunity statuses
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OpportunityStatusDto>>> GetAllStatuses()
        {
            try
            {
                var statuses = await _statusRepository.GetAllStatusesAsync();
                var statusDtos = _mapper.Map<IEnumerable<OpportunityStatusDto>>(statuses);
                return Ok(statusDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all opportunity statuses");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get active opportunity statuses only
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<OpportunityStatusDto>>> GetActiveStatuses()
        {
            try
            {
                var statuses = await _statusRepository.GetActiveStatusesAsync();
                var statusDtos = _mapper.Map<IEnumerable<OpportunityStatusDto>>(statuses);
                return Ok(statusDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active opportunity statuses");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get opportunity status by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<OpportunityStatusDto>> GetStatusById(int id)
        {
            try
            {
                var status = await _statusRepository.GetStatusByIdAsync(id);
                if (status == null)
                {
                    return NotFound($"Opportunity status with ID {id} not found");
                }

                var statusDto = _mapper.Map<OpportunityStatusDto>(status);
                return Ok(statusDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting opportunity status with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get opportunity status by name
        /// </summary>
        [HttpGet("byname/{name}")]
        public async Task<ActionResult<OpportunityStatusDto>> GetStatusByName(string name)
        {
            try
            {
                var status = await _statusRepository.GetStatusByNameAsync(name);
                if (status == null)
                {
                    return NotFound($"Opportunity status '{name}' not found");
                }

                var statusDto = _mapper.Map<OpportunityStatusDto>(status);
                return Ok(statusDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting opportunity status with name: {Name}", name);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new opportunity status
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<OpportunityStatusDto>> CreateStatus([FromBody] CreateOpportunityStatusDto createStatusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if status name already exists
                var exists = await _statusRepository.StatusNameExistsAsync(createStatusDto.StatusName);
                if (exists)
                {
                    return Conflict($"Opportunity status '{createStatusDto.StatusName}' already exists");
                }

                var status = _mapper.Map<OpportunityStatus>(createStatusDto);
                var createdStatus = await _statusRepository.CreateStatusAsync(status);
                var statusDto = _mapper.Map<OpportunityStatusDto>(createdStatus);

                return CreatedAtAction(nameof(GetStatusById), new { id = statusDto.StatusId }, statusDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating opportunity status");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing opportunity status
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<OpportunityStatusDto>> UpdateStatus(int id, [FromBody] UpdateOpportunityStatusDto updateStatusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingStatus = await _statusRepository.GetStatusByIdAsync(id);
                if (existingStatus == null)
                {
                    return NotFound($"Opportunity status with ID {id} not found");
                }

                // Check if updated status name already exists (excluding current)
                if (!string.IsNullOrWhiteSpace(updateStatusDto.StatusName))
                {
                    var nameExists = await _statusRepository.StatusNameExistsAsync(updateStatusDto.StatusName);
                    if (nameExists && !existingStatus.StatusName?.Equals(updateStatusDto.StatusName, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        return Conflict($"Opportunity status '{updateStatusDto.StatusName}' already exists");
                    }
                }

                _mapper.Map(updateStatusDto, existingStatus);
                var updatedStatus = await _statusRepository.UpdateStatusAsync(existingStatus);
                var statusDto = _mapper.Map<OpportunityStatusDto>(updatedStatus);

                return Ok(statusDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating opportunity status with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete an opportunity status (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStatus(int id)
        {
            try
            {
                var exists = await _statusRepository.StatusExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Opportunity status with ID {id} not found");
                }

                var result = await _statusRepository.DeleteStatusAsync(id);
                if (!result)
                {
                    return StatusCode(500, "Error deleting the opportunity status");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting opportunity status with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}