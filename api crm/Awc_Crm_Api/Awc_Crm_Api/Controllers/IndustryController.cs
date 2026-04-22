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
    public class IndustryController : ControllerBase
    {
        private readonly IIndustryRepository _industryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<IndustryController> _logger;

        public IndustryController(
            IIndustryRepository industryRepository,
            IMapper mapper,
            ILogger<IndustryController> logger)
        {
            _industryRepository = industryRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all active industries
        /// </summary>
        /// <returns>List of industries</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<IndustryDto>), 200)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<IndustryDto>>> GetAllIndustries()
        {
            try
            {
                var industries = await _industryRepository.GetAllIndustriesAsync();
                var industryDtos = _mapper.Map<IEnumerable<IndustryDto>>(industries);
                return Ok(industryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all industries");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get industry by ID
        /// </summary>
        /// <param name="id">Industry ID</param>
        /// <returns>Single industry</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IndustryDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IndustryDto>> GetIndustryById(int id)
        {
            try
            {
                var industry = await _industryRepository.GetIndustryByIdAsync(id);
                if (industry == null)
                {
                    return NotFound($"Industry with ID {id} not found");
                }

                var industryDto = _mapper.Map<IndustryDto>(industry);
                return Ok(industryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting industry with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new industry
        /// </summary>
        /// <param name="createIndustryDto">Industry data</param>
        /// <returns>Created industry</returns>
        [HttpPost]
        [ProducesResponseType(typeof(IndustryDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IndustryDto>> CreateIndustry([FromBody] CreateIndustryDto createIndustryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if industry type already exists
                var exists = await _industryRepository.IndustryTypeExistsAsync(createIndustryDto.IndustryType);
                if (exists)
                {
                    return Conflict($"Industry type '{createIndustryDto.IndustryType}' already exists");
                }

                var industry = _mapper.Map<Industry>(createIndustryDto);
                var createdIndustry = await _industryRepository.CreateIndustryAsync(industry);
                var industryDto = _mapper.Map<IndustryDto>(createdIndustry);

                return CreatedAtAction(nameof(GetIndustryById), new { id = industryDto.IndustryId }, industryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating industry");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing industry
        /// </summary>
        /// <param name="id">Industry ID</param>
        /// <param name="updateIndustryDto">Updated industry data</param>
        /// <returns>Updated industry</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(IndustryDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IndustryDto>> UpdateIndustry(int id, [FromBody] UpdateIndustryDto updateIndustryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingIndustry = await _industryRepository.GetIndustryByIdAsync(id);
                if (existingIndustry == null)
                {
                    return NotFound($"Industry with ID {id} not found");
                }

                // Check if updated industry type already exists (excluding current)
                if (!string.IsNullOrWhiteSpace(updateIndustryDto.IndustryType))
                {
                    var exists = await _industryRepository.IndustryTypeExistsAsync(updateIndustryDto.IndustryType);
                    if (exists && !existingIndustry.IndustryType?.Equals(updateIndustryDto.IndustryType, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        return Conflict($"Industry type '{updateIndustryDto.IndustryType}' already exists");
                    }
                }

                _mapper.Map(updateIndustryDto, existingIndustry);
                var updatedIndustry = await _industryRepository.UpdateIndustryAsync(existingIndustry);
                var industryDto = _mapper.Map<IndustryDto>(updatedIndustry);

                return Ok(industryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating industry with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete an industry (soft delete)
        /// </summary>
        /// <param name="id">Industry ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteIndustry(int id)
        {
            try
            {
                var exists = await _industryRepository.IndustryExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Industry with ID {id} not found");
                }

                var result = await _industryRepository.DeleteIndustryAsync(id);
                if (!result)
                {
                    return StatusCode(500, "Error deleting the industry");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting industry with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}