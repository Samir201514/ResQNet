using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.DAL.Repositories
{
    public class RequestAssignmentRepository
        : IRequestAssignmentRepository
    {
        private readonly AppDbContext _context;

        public RequestAssignmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RequestAssignment?> GetByRequestIdAsync(
            int requestId)
        {
            return await _context.RequestAssignments
                .FirstOrDefaultAsync(a => a.EmergencyRequestId == requestId);
        }

        public async Task AddAsync(RequestAssignment assignment)
        {
            await _context.RequestAssignments.AddAsync(assignment);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}