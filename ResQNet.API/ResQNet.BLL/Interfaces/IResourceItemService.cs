using ResQNet.BLL.DTOs.ResourceItem;

namespace ResQNet.BLL.Interfaces
{
    public interface IResourceItemService
    {
        Task<ResourceItemResponseDto> CreateAsync(
            CreateResourceItemDto dto,
            string userId,
            int organizationId);

        Task<IEnumerable<ResourceItemResponseDto>> GetByOrganizationAsync(
            string userId,
            int organizationId);

        Task<ResourceItemResponseDto?> GetByIdAsync(
            int id,
            string userId,
            int organizationId);

        Task<ResourceItemResponseDto?> UpdateAsync(
            int id,
            UpdateResourceItemDto dto,
            string userId,
            int organizationId);
    }
}