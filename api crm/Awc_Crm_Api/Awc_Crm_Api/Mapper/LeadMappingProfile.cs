using AutoMapper;
using Awc_Crm_Api.DTOs;
using Awc_Crm_Api.Models;

namespace Awc_Crm_Api.Mapper
{
    public class LeadMappingProfile : Profile
    {
        public LeadMappingProfile()
        {
            CreateMap<UpdateLeadDto, LeadDetail>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
