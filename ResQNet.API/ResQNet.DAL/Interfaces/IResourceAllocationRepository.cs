using ResQNet.DAL.Models;

namespace ResQNet.DAL.Interfaces
{
    public interface IResourceAllocationRepository
    {
        Task<ResourceAllocation?> GetByIdAsync(int id);
        Task<ResourceAllocation?> GetByRequestIdAsync(int emergencyRequestId);
        Task AddAsync(ResourceAllocation allocation);
        Task SaveChangesAsync();
    }
}