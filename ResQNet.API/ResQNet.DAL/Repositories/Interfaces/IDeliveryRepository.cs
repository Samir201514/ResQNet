using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories.Interfaces
{
    public interface IDeliveryRepository
    {
        Task<Delivery?> GetByIdAsync(int id);
        Task<Delivery?> GetByAllocationIdAsync(int allocationId);
        Task AddAsync(Delivery delivery);
        Task SaveChangesAsync();
    }
}