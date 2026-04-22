using AutoMapper;
using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Lead mappings (existing)
            CreateMap<LeadDetail, LeadDetailDto>();
            CreateMap<CreateLeadDto, LeadDetail>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.LeadId, opt => opt.Ignore());

            CreateMap<UpdateLeadDto, LeadDetail>()
                .ForMember(dest => dest.LeadId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Product Master mappings
            CreateMap<ProductMaster, ProductMasterDto>();
            CreateMap<CreateProductMasterDto, ProductMaster>()
                .ForMember(dest => dest.ProductId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // SubProduct mappings
            CreateMap<SubProduct, SubProductDto>()
                .ForMember(dest => dest.ProductName, opt => opt.Ignore()); // Will be populated manually if needed

            CreateMap<CreateSubProductDto, SubProduct>()
                .ForMember(dest => dest.SubProductId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Industry mappings
            CreateMap<Industry, IndustryDto>();
            CreateMap<CreateIndustryDto, Industry>()
                .ForMember(dest => dest.IndustryId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<UpdateIndustryDto, Industry>()
                .ForMember(dest => dest.IndustryId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ServiceType mappings
            CreateMap<ServiceType, ServiceTypeDto>();
            CreateMap<CreateServiceTypeDto, ServiceType>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<UpdateServiceTypeDto, ServiceType>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ServiceCategory mappings
            CreateMap<ServiceCategory, ServiceCategoryDto>();
            CreateMap<CreateServiceCategoryDto, ServiceCategory>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<UpdateServiceCategoryDto, ServiceCategory>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Opportunity Status mappings
            CreateMap<OpportunityStatus, OpportunityStatusDto>();
            CreateMap<CreateOpportunityStatusDto, OpportunityStatus>()
                .ForMember(dest => dest.StatusId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateOpportunityStatusDto, OpportunityStatus>()
                .ForMember(dest => dest.StatusId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}