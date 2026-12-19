using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.DAL.Repositories
{
    public class DisasterRepository : IDisasterRepository
    {
        private readonly AppDbContext _context;

        public DisasterRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DisasterEvent?> GetByIdAsync(int id)
        {
            return await _context.DisasterEvents
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<DisasterEvent>> GetByOrganizationAsync(
            int organizationId)
        {
            return await _context.DisasterEvents
                .Where(d => d.OrganizationId == organizationId)
                .ToListAsync();
        }

        public async Task<List<DisasterEvent>> GetPublishedAsync()
        {
            return await _context.DisasterEvents
                .Where(d => d.IsPublished)
                .ToListAsync();
        }

        public async Task AddAsync(DisasterEvent disaster)
        {
            await _context.DisasterEvents.AddAsync(disaster);
        }

        public Task UpdateAsync(DisasterEvent disaster)
        {
            _context.DisasterEvents.Update(disaster);

            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}