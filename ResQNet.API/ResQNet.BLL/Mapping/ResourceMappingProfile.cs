using AutoMapper;
using ResQNet.BLL.DTOs.Delivery;
using ResQNet.BLL.DTOs.ResourceAllocation;
using ResQNet.BLL.DTOs.ResourceItem;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Mapping
{
    public class ResourceMappingProfile : Profile
    {
        public ResourceMappingProfile()
        {
            CreateMap<ResourceItem, ResourceItemResponseDto>();
            CreateMap<CreateResourceItemDto, ResourceItem>();
            CreateMap<UpdateResourceItemDto, ResourceItem>();

            CreateMap<ResourceAllocation, ResourceAllocationResponseDto>();
            CreateMap<Delivery, DeliveryResponseDto>();
        }
    }
}