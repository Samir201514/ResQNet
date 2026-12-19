using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.DAL.Repositories
{
    public class EmergencyRequestRepository
        : IEmergencyRequestRepository
    {
        private readonly AppDbContext _context;

        public EmergencyRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmergencyRequest?> GetByIdAsync(int id)
        {
            return await _context.EmergencyRequests
                .Include(r => r.DisasterEvent)
                .Include(r => r.Assignment)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<EmergencyRequest>> GetByRequesterAsync(
            string userId)
        {
            return await _context.EmergencyRequests
                .Where(r => r.RequesterUserId == userId)
                .ToListAsync();
        }

        public async Task AddAsync(EmergencyRequest request)
        {
            await _context.EmergencyRequests.AddAsync(request);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}