using ResQNet.BLL.DTOs.ResourceAllocation;

namespace ResQNet.BLL.Interfaces
{
    public interface IResourceAllocationService
    {
        Task<ResourceAllocationResponseDto> AllocateAsync(
            AllocateResourceDto dto,
            string allocatedByUserId,
            int organizationId);

        Task<ResourceAllocationResponseDto?> GetByRequestIdAsync(
            int emergencyRequestId,
            string userId,
            int organizationId);
    }
}