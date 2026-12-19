using AutoMapper;
using ResQNet.BLL.DTOs.Membership;
using ResQNet.BLL.DTOs.Organization;
using ResQNet.BLL.DTOs.User;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Mapper
{
    public class UserOrganizationMappingProfile : Profile
    {
        public UserOrganizationMappingProfile()
        {
            CreateMap<UserProfile, UserDto>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.MapFrom(src => src.UserId))
                .ForMember(
                    dest => dest.Email,
                    opt => opt.MapFrom(src => src.User.Email));

            CreateMap<UpdateUserDto, UserProfile>();

            CreateMap<Organization, OrganizationDto>();

            CreateMap<CreateOrganizationDto, Organization>();

            CreateMap<UpdateOrganizationDto, Organization>();

            CreateMap<OrganizationMembership, MembershipDto>()
                .ForMember(
                    dest => dest.DisplayName,
                    opt => opt.MapFrom(src => src.User.Profile!.DisplayName))
                .ForMember(
                    dest => dest.Email,
                    opt => opt.MapFrom(src => src.User.Email));
        }
    }
}