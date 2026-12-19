using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Interfaces
{
    public interface IMembershipRepository
    {
        Task<OrganizationMembership?> GetByIdAsync(int id);

        Task<OrganizationMembership?> GetByOrganizationAndUserAsync(int organizationId, string userId);

        Task<List<OrganizationMembership>> GetByOrganizationIdAsync(int organizationId);

        Task<OrganizationMembership> CreateAsync(OrganizationMembership membership);

        Task<OrganizationMembership> UpdateAsync(OrganizationMembership membership);

        Task<int> CountActiveAdminsAsync(int organizationId);
    }
}