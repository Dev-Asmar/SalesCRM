using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Awc_Crm_Api.Models;
using Awc_Crm_Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Services
{
    public class LeadOpportunityService : ILeadOpportunityService
    {
        private readonly ILeadRepository _leadRepository;
        private readonly IOpportunityStatusRepository _opportunityStatusRepository;
        private readonly ILogger<LeadOpportunityService> _logger;

        public LeadOpportunityService(
            ILeadRepository leadRepository,
            IOpportunityStatusRepository opportunityStatusRepository,
            ILogger<LeadOpportunityService> logger)
        {
            _leadRepository = leadRepository;
            _opportunityStatusRepository = opportunityStatusRepository;
            _logger = logger;
        }

        public async Task<LeadOpportunityResponse> CreateLeadOpportunityAsync(LeadOpportunityRequest request)
        {
            try
            {
                _logger.LogInformation("Creating lead for company: {CompanyName}", request.CompanyName);

                // Create LeadDetail directly from request (matches your table structure)
                var leadDetail = new LeadDetail
                {
                    CompanyName = request.CompanyName,
                    ContactPersonName = request.ContactPersonName,
                    LeadSourceEmail = request.LeadSourceEmail,
                    LeadSourceMobileNo = request.LeadSourceMobileNo,
                    ProjectName = request.ProjectName,
                    TotalOpportunitySizeInr = request.TotalOpportunitySizeInr,
                    ProductTypeId = request.ProductTypeId,
                    SubProductId = request.SubProductId,
                    OpportunityStatusId = request.OpportunityStatusId,
                    LeadSourceId = request.LeadSourceId,
                    IndustryId = request.IndustryId,
                    TechPersonAwcId = request.TechPersonAwcId,
                    Remarks = request.Remarks,
                    CreatedById = request.CreatedById ?? 1,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _logger.LogInformation("Saving lead to database...");

                // Save to database
                var createdLead = await _leadRepository.CreateLeadAsync(leadDetail);

                // Get opportunity status name for response
                string? statusName = null;
                if (request.OpportunityStatusId.HasValue)
                {
                    var status = await _opportunityStatusRepository.GetStatusByIdAsync(request.OpportunityStatusId.Value);
                    statusName = status?.StatusName;
                }

                // Handle notification if requested
                if (request.NotifySalesTeam == true)
                {
                    _logger.LogInformation($"Sales team notification requested for lead {createdLead.LeadId}");
                    // Implement notification logic here
                }

                var response = new LeadOpportunityResponse
                {
                    Success = true,
                    Message = "Lead created successfully",
                    LeadId = createdLead.LeadId,
                    CreatedAt = createdLead.CreatedAt,
                    CompanyName = createdLead.CompanyName,
                    ProjectName = createdLead.ProjectName,
                    TotalOpportunitySize = createdLead.TotalOpportunitySizeInr,
                    OpportunityStatus = statusName
                };

                _logger.LogInformation($"Lead {createdLead.LeadId} created successfully");
                return response;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error creating lead");

                var innerMessage = dbEx.InnerException != null ? dbEx.InnerException.Message : dbEx.Message;

                // Check for foreign key violations
                if (innerMessage.Contains("FOREIGN KEY"))
                {
                    return new LeadOpportunityResponse
                    {
                        Success = false,
                        Message = "Invalid reference ID. Please check that all IDs (Industry, Product, Lead Source, etc.) exist."
                    };
                }

                return new LeadOpportunityResponse
                {
                    Success = false,
                    Message = $"Database error: {innerMessage}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating lead");
                return new LeadOpportunityResponse
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<LeadOpportunityResponse> CreateSimpleLeadAsync(SimpleLeadRequest request)
        {
            try
            {
                // Calculate total opportunity size if both values provided
                decimal? totalSize = null;
                if (request.OpportunitySize.HasValue && request.Quantity.HasValue)
                {
                    totalSize = request.OpportunitySize.Value * request.Quantity.Value;
                }

                // Map to full request
                var fullRequest = new LeadOpportunityRequest
                {
                    CompanyName = request.CompanyName,
                    ContactPersonName = request.ContactPersonName,
                    LeadSourceEmail = request.EmailAddress,
                    LeadSourceMobileNo = request.PhoneNumber,
                    ProjectName = request.ProjectName,
                    TotalOpportunitySizeInr = totalSize,
                    ProductTypeId = request.MainProductId,
                    OpportunityStatusId = request.OpportunityStatusId,
                    LeadSourceId = request.LeadSourceId,
                    IndustryId = request.IndustryId,
                    Remarks = request.Remarks,
                    CreatedById = 1
                };

                return await CreateLeadOpportunityAsync(fullRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in simple lead creation");
                return new LeadOpportunityResponse
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}