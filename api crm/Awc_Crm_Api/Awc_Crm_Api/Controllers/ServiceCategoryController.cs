using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.Repositories;
using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Data;


namespace Awc_Crm_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ServiceCategoryController : ControllerBase
    {
        private readonly IServiceCategoryRepository _serviceCategoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceCategoryController> _logger;
        private readonly ApplicationDbContext _context;


        public ServiceCategoryController(
            IServiceCategoryRepository serviceCategoryRepository,
            IMapper mapper,
            ApplicationDbContext context,
            ILogger<ServiceCategoryController> logger)
        {
            _serviceCategoryRepository = serviceCategoryRepository;
            _mapper = mapper;
            _logger = logger;
            _context = context;
        }

    
     
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceCategoryDto>>> GetAllServiceCategories()
        {
            try
            {
              
                var serviceCategories = await _serviceCategoryRepository.GetAllServiceCategoriesAsync();
                var serviceCategoryDtos = _mapper.Map<IEnumerable<ServiceCategoryDto>>(serviceCategories);
                return Ok(serviceCategoryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all service categories");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get service category by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceCategoryDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ServiceCategoryDto>> GetServiceCategoryById(int id)
        {
            try
            {
                var serviceCategory = await _serviceCategoryRepository.GetServiceCategoryByIdAsync(id);
                if (serviceCategory == null)
                {
                    return NotFound($"Service category with ID {id} not found");
                }

                var serviceCategoryDto = _mapper.Map<ServiceCategoryDto>(serviceCategory);
                return Ok(serviceCategoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting service category with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new service category
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceCategoryDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ServiceCategoryDto>> CreateServiceCategory([FromBody] CreateServiceCategoryDto createServiceCategoryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if service category name already exists
                var exists = await _serviceCategoryRepository.ServiceCategoryNameExistsAsync(createServiceCategoryDto.ServiceCategoryName);
                if (exists)
                {
                    return Conflict($"Service category '{createServiceCategoryDto.ServiceCategoryName}' already exists");
                }

                var serviceCategory = _mapper.Map<ServiceCategory>(createServiceCategoryDto);
                var createdServiceCategory = await _serviceCategoryRepository.CreateServiceCategoryAsync(serviceCategory);
                var serviceCategoryDto = _mapper.Map<ServiceCategoryDto>(createdServiceCategory);

                return CreatedAtAction(nameof(GetServiceCategoryById), new { id = serviceCategoryDto.Id }, serviceCategoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service category");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing service category
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ServiceCategoryDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ServiceCategoryDto>> UpdateServiceCategory(int id, [FromBody] UpdateServiceCategoryDto updateServiceCategoryDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingServiceCategory = await _serviceCategoryRepository.GetServiceCategoryByIdAsync(id);
                if (existingServiceCategory == null)
                {
                    return NotFound($"Service category with ID {id} not found");
                }

                // Check if updated category name already exists (excluding current)
                if (!string.IsNullOrWhiteSpace(updateServiceCategoryDto.ServiceCategoryName))
                {
                    var exists = await _serviceCategoryRepository.ServiceCategoryNameExistsAsync(updateServiceCategoryDto.ServiceCategoryName);
                    if (exists && !existingServiceCategory.ProjectTypeName?.Equals(updateServiceCategoryDto.ServiceCategoryName, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        return Conflict($"Service category '{updateServiceCategoryDto.ServiceCategoryName}' already exists");
                    }
                }

                _mapper.Map(updateServiceCategoryDto, existingServiceCategory);
                var updatedServiceCategory = await _serviceCategoryRepository.UpdateServiceCategoryAsync(existingServiceCategory);
                var serviceCategoryDto = _mapper.Map<ServiceCategoryDto>(updatedServiceCategory);

                return Ok(serviceCategoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service category with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete a service category (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteServiceCategory(int id)
        {
            try
            {
                var exists = await _serviceCategoryRepository.ServiceCategoryExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Service category with ID {id} not found");
                }

                var result = await _serviceCategoryRepository.DeleteServiceCategoryAsync(id);
                if (!result)
                {
                    return StatusCode(500, "Error deleting the service category");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service category with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}