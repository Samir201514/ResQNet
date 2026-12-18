using ResQNet.BLL.DTOs.ResourceItem;

namespace ResQNet.BLL.Services.Interfaces
{
    public interface IResourceItemService
    {
        Task<ResourceItemResponseDto> CreateAsync(CreateResourceItemDto dto, int organizationId);
        Task<IEnumerable<ResourceItemResponseDto>> GetByOrganizationAsync(int organizationId);
        Task<ResourceItemResponseDto?> GetByIdAsync(int id, int organizationId);
        Task<ResourceItemResponseDto?> UpdateAsync(int id, UpdateResourceItemDto dto, int organizationId);
    }
}