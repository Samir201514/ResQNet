using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Repositories
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly AppDbContext _context;

        public OrganizationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Organization?> GetByIdAsync(int id)
        {
            return await _context.Organizations
                .Include(o => o.Memberships)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Organization>> GetByUserIdAsync(string userId)
        {
            return await _context.Organizations
                .Where(o => o.Memberships.Any( m => m.UserId == userId && m.IsActive)).ToListAsync();
        }

        public async Task<Organization> CreateWithAdminAsync(Organization organization, OrganizationMembership membership)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Organizations.AddAsync(organization);
                await _context.SaveChangesAsync();

                membership.OrganizationId = organization.Id;

                await _context.OrganizationMemberships.AddAsync(membership);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return organization;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Organization> UpdateAsync(Organization organization)
        {
            _context.Organizations.Update(organization);
            await _context.SaveChangesAsync();

            return organization;
        }

    }
}
