using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly AppDbContext _context;

        public MembershipRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OrganizationMembership?> GetByIdAsync(int id)
        {
            return await _context.OrganizationMemberships
                .Include(m => m.User)
                .ThenInclude(u => u.Profile)
                .Include(m => m.Organization)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<OrganizationMembership?> GetByOrganizationAndUserAsync(
            int organizationId,
            string userId)
        {
            return await _context.OrganizationMemberships
                .FirstOrDefaultAsync(m =>
                    m.OrganizationId == organizationId &&
                    m.UserId == userId);
        }

        public async Task<List<OrganizationMembership>> GetByOrganizationIdAsync(int organizationId)
        {
            return await _context.OrganizationMemberships
                .Include(m => m.User)
                .ThenInclude(u => u.Profile)
                .Where(m =>
                    m.OrganizationId == organizationId &&
                    m.IsActive)
                .ToListAsync();
        }

        public async Task<OrganizationMembership> CreateAsync(OrganizationMembership membership)
        {
            await _context.OrganizationMemberships.AddAsync(membership);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(membership.Id))!;
        }

        public async Task<OrganizationMembership> UpdateAsync(OrganizationMembership membership)
        {
            _context.OrganizationMemberships.Update(membership);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(membership.Id))!;
        }

        public async Task<int> CountActiveAdminsAsync(int organizationId)
        {
            return await _context.OrganizationMemberships
                .CountAsync(m =>
                    m.OrganizationId == organizationId &&
                    m.Role == OrganizationRole.Admin &&
                    m.IsActive);
        }
    }
}