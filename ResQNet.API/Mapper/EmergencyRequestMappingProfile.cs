using AutoMapper;
using ResQNet.BLL.DTOs.EmergencyRequests;
using ResQNet.DAL.Models;

namespace ResQNet.API.Mapper
{
    public class EmergencyRequestMappingProfile : Profile
    {
        public EmergencyRequestMappingProfile()
        {
            CreateMap<EmergencyRequest, EmergencyRequestResponseDto>();
        }
    }
}