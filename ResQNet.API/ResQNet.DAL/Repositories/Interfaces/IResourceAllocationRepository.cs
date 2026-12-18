using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories.Interfaces
{
    public interface IResourceAllocationRepository
    {
        Task<ResourceAllocation?> GetByIdAsync(int id);
        Task<ResourceAllocation?> GetByRequestIdAsync(int emergencyRequestId);
        Task AddAsync(ResourceAllocation allocation);
        Task SaveChangesAsync();
    }
}