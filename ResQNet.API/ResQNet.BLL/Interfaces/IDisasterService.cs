using ResQNet.BLL.DTOs.Disasters;

namespace ResQNet.BLL.Interfaces
{
    public interface IDisasterService
    {
        Task<DisasterResponseDto> CreateAsync(
            CreateDisasterDto dto,
            string userId,
            int organizationId);

        Task<DisasterResponseDto?> GetByIdAsync(int id);

        Task<List<DisasterResponseDto>> GetByOrganizationAsync(
            string userId,
            int organizationId);

        Task<List<DisasterResponseDto>> GetPublishedAsync();

        Task<bool> UpdateAsync(
            int id,
            UpdateDisasterDto dto,
            string userId,
            int organizationId);

        Task<bool> PublishAsync(
            int id,
            string userId,
            int organizationId);
    }
}