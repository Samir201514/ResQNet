using ResQNet.BLL.DTOs.ResourceAllocation;

namespace ResQNet.BLL.Services.Interfaces
{
    public interface IResourceAllocationService
    {
        Task<ResourceAllocationResponseDto> AllocateAsync(AllocateResourceDto dto, string allocatedByUserId, int organizationId);
        Task<ResourceAllocationResponseDto?> GetByRequestIdAsync(int emergencyRequestId, int organizationId);
    }
}