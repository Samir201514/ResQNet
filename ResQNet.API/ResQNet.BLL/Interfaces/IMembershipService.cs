using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Interfaces
{
    public interface IMembershipService
    {
        Task<OrganizationMembership> AddAsync(
            int organizationId,
            string actorUserId,
            string email,
            OrganizationRole role);

        Task<List<OrganizationMembership>> GetMembersAsync(
            int organizationId,
            string actorUserId);

        Task<OrganizationMembership> UpdateRoleAsync(
            int organizationId,
            int membershipId,
            string actorUserId,
            OrganizationRole role);

        Task RemoveAsync(
            int organizationId,
            int membershipId,
            string actorUserId);
    }
}