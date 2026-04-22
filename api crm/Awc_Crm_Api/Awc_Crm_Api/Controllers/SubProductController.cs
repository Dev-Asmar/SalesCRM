using System;
using System.Collections.Generic;
using System.Linq;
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
    public class SubProductController : ControllerBase
    {
        private readonly ISubProductRepository _subProductRepository;
        private readonly IProductMasterRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<SubProductController> _logger;

        public SubProductController(
            ISubProductRepository subProductRepository,
            IProductMasterRepository productRepository,
            IMapper mapper,
            ILogger<SubProductController> logger)
        {
            _subProductRepository = subProductRepository;
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all active sub-products
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubProductDto>>> GetAllSubProducts()
        {
            try
            {
                var subProducts = await _subProductRepository.GetAllSubProductsAsync();
                var subProductDtos = _mapper.Map<IEnumerable<SubProductDto>>(subProducts);

                // Enrich with product names
                foreach (var dto in subProductDtos)
                {
                    if (dto.ProductId.HasValue)
                    {
                        var product = await _productRepository.GetProductByIdAsync(dto.ProductId.Value);
                        dto.ProductName = product?.ProductName;
                    }
                }

                return Ok(subProductDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all sub-products");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get sub-product by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SubProductDto>> GetSubProductById(int id)
        {
            try
            {
                var subProduct = await _subProductRepository.GetSubProductByIdAsync(id);
                if (subProduct == null)
                {
                    return NotFound($"Sub-product with ID {id} not found");
                }

                var subProductDto = _mapper.Map<SubProductDto>(subProduct);

                // Enrich with product name
                if (subProduct.ProductId.HasValue)
                {
                    var product = await _productRepository.GetProductByIdAsync(subProduct.ProductId.Value);
                    subProductDto.ProductName = product?.ProductName;
                }

                return Ok(subProductDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sub-product with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get sub-products by product ID
        /// </summary>
        [HttpGet("by-product/{productId}")]
        public async Task<ActionResult<IEnumerable<SubProductDto>>> GetSubProductsByProductId(int productId)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(productId);
                if (product == null)
                {
                    return NotFound($"Product with ID {productId} not found");
                }

                var subProducts = await _subProductRepository.GetSubProductsByProductIdAsync(productId);
                var subProductDtos = _mapper.Map<IEnumerable<SubProductDto>>(subProducts);

                // Add product name to all
                foreach (var dto in subProductDtos)
                {
                    dto.ProductName = product.ProductName;
                }

                return Ok(subProductDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sub-products for product ID: {ProductId}", productId);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Create a new sub-product
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<SubProductDto>> CreateSubProduct([FromBody] CreateSubProductDto createSubProductDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verify that the referenced product exists
                if (createSubProductDto.ProductId.HasValue)
                {
                    var productExists = await _productRepository.ProductExistsAsync(createSubProductDto.ProductId.Value);
                    if (!productExists)
                    {
                        return BadRequest($"Product with ID {createSubProductDto.ProductId} does not exist");
                    }
                }

                var subProduct = _mapper.Map<SubProduct>(createSubProductDto);
                var createdSubProduct = await _subProductRepository.CreateSubProductAsync(subProduct);
                var subProductDto = _mapper.Map<SubProductDto>(createdSubProduct);

                // Add product name
                if (createdSubProduct.ProductId.HasValue)
                {
                    var product = await _productRepository.GetProductByIdAsync(createdSubProduct.ProductId.Value);
                    subProductDto.ProductName = product?.ProductName;
                }

                return CreatedAtAction(nameof(GetSubProductById), new { id = subProductDto.SubProductId }, subProductDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sub-product");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update an existing sub-product
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<SubProductDto>> UpdateSubProduct(int id, [FromBody] CreateSubProductDto updateSubProductDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingSubProduct = await _subProductRepository.GetSubProductByIdAsync(id);
                if (existingSubProduct == null)
                {
                    return NotFound($"Sub-product with ID {id} not found");
                }

                // Verify that the referenced product exists if product ID is being updated
                if (updateSubProductDto.ProductId.HasValue &&
                    updateSubProductDto.ProductId != existingSubProduct.ProductId)
                {
                    var productExists = await _productRepository.ProductExistsAsync(updateSubProductDto.ProductId.Value);
                    if (!productExists)
                    {
                        return BadRequest($"Product with ID {updateSubProductDto.ProductId} does not exist");
                    }
                }

                _mapper.Map(updateSubProductDto, existingSubProduct);
                var updatedSubProduct = await _subProductRepository.UpdateSubProductAsync(existingSubProduct);
                var subProductDto = _mapper.Map<SubProductDto>(updatedSubProduct);

                // Add product name
                if (updatedSubProduct.ProductId.HasValue)
                {
                    var product = await _productRepository.GetProductByIdAsync(updatedSubProduct.ProductId.Value);
                    subProductDto.ProductName = product?.ProductName;
                }

                return Ok(subProductDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sub-product with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete a sub-product (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubProduct(int id)
        {
            try
            {
                var exists = await _subProductRepository.SubProductExistsAsync(id);
                if (!exists)
                {
                    return NotFound($"Sub-product with ID {id} not found");
                }

                var result = await _subProductRepository.DeleteSubProductAsync(id);
                if (!result)
                {
                    return StatusCode(500, "Error deleting the sub-product");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sub-product with ID: {Id}", id);
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}