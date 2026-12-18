using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.DAL.Repositories
{
    public class ResourceItemRepository : IResourceItemRepository
    {
        private readonly AppDbContext _context;

        public ResourceItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResourceItem?> GetByIdAsync(int id)
        {
            return await _context.ResourceItems
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<ResourceItem>> GetByOrganizationAsync(int organizationId)
        {
            return await _context.ResourceItems
                .Where(r => r.OrganizationId == organizationId)
                .ToListAsync();
        }

        public async Task AddAsync(ResourceItem resourceItem)
        {
            await _context.ResourceItems.AddAsync(resourceItem);
        }

        public void Update(ResourceItem resourceItem)
        {
            _context.ResourceItems.Update(resourceItem);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}