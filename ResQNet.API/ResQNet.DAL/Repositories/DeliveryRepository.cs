using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories
{
    public class DeliveryRepository : IDeliveryRepository
    {
        private readonly AppDbContext _context;

        public DeliveryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Delivery?> GetByIdAsync(int id)
        {
            return await _context.Deliveries
                .Include(d => d.ResourceAllocation)
                    .ThenInclude(a => a.EmergencyRequest)
                        .ThenInclude(r => r.DisasterEvent)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Delivery?> GetByAllocationIdAsync(int allocationId)
        {
            return await _context.Deliveries
                .FirstOrDefaultAsync(d => d.ResourceAllocationId == allocationId);
        }

        public async Task AddAsync(Delivery delivery)
        {
            await _context.Deliveries.AddAsync(delivery);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}