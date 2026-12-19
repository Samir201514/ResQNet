using AutoMapper;
using ResQNet.BLL.DTOs.Disasters;
using ResQNet.DAL.Models;

namespace ResQNet.API.Mapper
{
    public class DisasterMappingProfile : Profile
    {
        public DisasterMappingProfile()
        {
            CreateMap<DisasterEvent, DisasterResponseDto>();

            CreateMap<UpdateDisasterDto, DisasterEvent>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.OrganizationId, opt => opt.Ignore())
                .ForMember(d => d.IsPublished, opt => opt.Ignore())
                .ForMember(d => d.EmergencyRequests, opt => opt.Ignore());
        }
    }
}