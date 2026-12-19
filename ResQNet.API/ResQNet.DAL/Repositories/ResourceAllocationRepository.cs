using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.DAL.Repositories
{
    public class ResourceAllocationRepository : IResourceAllocationRepository
    {
        private readonly AppDbContext _context;

        public ResourceAllocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResourceAllocation?> GetByIdAsync(int id)
        {
            return await _context.ResourceAllocations
                // TODO (Uncomment after Member 2 merges EmergencyRequest model)
                // .Include(a => a.EmergencyRequest)
                .Include(a => a.Delivery)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<ResourceAllocation?> GetByRequestIdAsync(int emergencyRequestId)
        {
            return await _context.ResourceAllocations
                .FirstOrDefaultAsync(a => a.EmergencyRequestId == emergencyRequestId);
        }

        public async Task AddAsync(ResourceAllocation allocation)
        {
            await _context.ResourceAllocations.AddAsync(allocation);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}