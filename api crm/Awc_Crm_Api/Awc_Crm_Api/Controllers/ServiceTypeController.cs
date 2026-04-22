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
    public class ServiceTypeController : ControllerBase
    {
        private readonly IServiceTypeRepository _serviceTypeRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceTypeController> _logger;

        public ServiceTypeController(
            IServiceTypeRepository serviceTypeRepository,
            IMapper mapper,
            ILogger<ServiceTypeController> logger)
        {
            _serviceTypeRepository = serviceTypeRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all active service types
        /// </summary>
        [HttpGet]
    

        public async Task<ActionResult<IEnumerable<ServiceTypeDto>>> GetAllServiceTypes()
        {
            try
            {
                var serviceTypes = await _serviceTypeRepository.GetAllServiceTypesAsync();
              
                return Ok(serviceTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all service types");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get service type by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceTypeDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ServiceTypeDto>> GetServiceTypeById(int id)
        {
            try
            {
                var serviceType = await _serviceTypeRepository.GetServiceTypeByIdAsync(id);
                if (serviceType == null)
                {
                    return NotFound($"Service type with ID {id} not found");
                }

                var serviceTypeDto = _mapper.Map<ServiceTypeDto>(serviceType);
                return Ok(serviceTypeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting service type with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new service type
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceTypeDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ServiceTypeDto>> CreateServiceType([FromBody] CreateServiceTypeDto createServiceTypeDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if service name already exists
                var exists = await _serviceTypeRepository.ServiceNameExistsAsync(createServiceTypeDto.ServiceName);
                if (exists)
                {
                    return Conflict($"Service type '{createServiceTypeDto.ServiceName}' already exists");
                }

                var serviceType = _mapper.Map<ServiceType>(createServiceTypeDto);
                var createdServiceType = await _serviceTypeRepository.CreateServiceTypeAsync(serviceType);
                var serviceTypeDto = _mapper.Map<ServiceTypeDto>(createdServiceType);

                return CreatedAtAction(nameof(GetServiceTypeById), new { id = serviceTypeDto.Id }, serviceTypeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service type");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing service type
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ServiceTypeDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<ServiceTypeDto>> UpdateServiceType(int id, [FromBody] UpdateServiceTypeDto updateServiceTypeDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingServiceType = await _serviceTypeRepository.GetServiceTypeByIdAsync(id);
                if (existingServiceType == null)
                {
                    return NotFound($"Service type with ID {id} not found");
                }

                // Check if updated service name already exists (excluding current)
                if (!string.IsNullOrWhiteSpace(updateServiceTypeDto.ServiceName))
                {
                    var exists = await _serviceTypeRepository.ServiceNameExistsAsync(updateServiceTypeDto.ServiceName);
                    if (exists && !existingServiceType.TypeName?.Equals(updateServiceTypeDto.ServiceName, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        return Conflict($"Service type '{updateServiceTypeDto.ServiceName}' already exists");
                    }
                }

                _mapper.Map(updateServiceTypeDto, existingServiceType);
                var updatedServiceType = await _serviceTypeRepository.UpdateServiceTypeAsync(existingServiceType);
                var serviceTypeDto = _mapper.Map<ServiceTypeDto>(updatedServiceType);

                return Ok(serviceTypeDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service type with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete a service type (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteServiceType(int id)
        {
            try
            {
                var exists = await _serviceTypeRepository.ServiceTypeExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Service type with ID {id} not found");
                }

                var result = await _serviceTypeRepository.DeleteServiceTypeAsync(id);
                if (!result)
                {
                    return StatusCode(500, "Error deleting the service type");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service type with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}