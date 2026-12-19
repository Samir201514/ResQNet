using ResQNet.DAL.Models;

namespace ResQNet.DAL.Interfaces
{
    public interface IResourceItemRepository
    {
        Task<ResourceItem?> GetByIdAsync(int id);
        Task<IEnumerable<ResourceItem>> GetByOrganizationAsync(int organizationId);
        Task AddAsync(ResourceItem resourceItem);
        void Update(ResourceItem resourceItem);
        Task SaveChangesAsync();
    }
}