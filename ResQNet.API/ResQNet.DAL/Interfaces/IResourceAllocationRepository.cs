using ResQNet.DAL.Models;

namespace ResQNet.DAL.Interfaces
{
    public interface IResourceAllocationRepository
    {
        Task<ResourceAllocation?> GetByIdAsync(int id);
        Task<ResourceAllocation?> GetByRequestIdAsync(int emergencyRequestId);
        Task<EmergencyRequest?> GetEmergencyRequestByIdAsync(int emergencyRequestId);
        Task AddAsync(ResourceAllocation allocation);
        Task SaveChangesAsync();

        Task CreateAllocationTransactionAsync(
            ResourceAllocation allocation,
            EmergencyRequest request,
            ResourceItem resourceItem,
            int quantity);
    }
}