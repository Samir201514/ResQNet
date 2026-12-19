using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Enums;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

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
                .Include(a => a.EmergencyRequest)
                .Include(a => a.Delivery)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<ResourceAllocation?> GetByRequestIdAsync(int emergencyRequestId)
        {
            return await _context.ResourceAllocations
                .Include(a => a.EmergencyRequest)
                    .ThenInclude(r => r.DisasterEvent)
                .FirstOrDefaultAsync(a => a.EmergencyRequestId == emergencyRequestId);
        }

        public async Task<EmergencyRequest?> GetEmergencyRequestByIdAsync(int emergencyRequestId)
        {
            return await _context.EmergencyRequests
                .Include(r => r.DisasterEvent)
                .Include(r => r.ResourceItem)
                .FirstOrDefaultAsync(r => r.Id == emergencyRequestId);
        }

        public async Task AddAsync(ResourceAllocation allocation)
        {
            await _context.ResourceAllocations.AddAsync(allocation);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task CreateAllocationTransactionAsync(
            ResourceAllocation allocation,
            EmergencyRequest request,
            ResourceItem resourceItem,
            int quantity)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                if (quantity <= 0 || resourceItem.AvailableQuantity < quantity)
                    throw new InvalidOperationException("Insufficient resource inventory.");

                resourceItem.AvailableQuantity -= quantity;
                request.Status = RequestStatus.Allocated;

                await _context.ResourceAllocations.AddAsync(allocation);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();

                throw new InvalidOperationException(
                    "Inventory was updated by another operation. Please refresh and try again.",
                    ex);
            }
            catch 
            {
                await transaction.RollbackAsync(); 
                throw;
            }
        }
    }
}