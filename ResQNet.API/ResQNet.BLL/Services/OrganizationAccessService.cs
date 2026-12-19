using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class OrganizationAccessService : IOrganizationAccessService
    {
        private readonly IMembershipRepository _membershipRepository;

        public OrganizationAccessService(IMembershipRepository membershipRepository)
        {
            _membershipRepository = membershipRepository;
        }

        public async Task<int> GetAuthorizedOrganizationIdAsync(
            string userId,
            int organizationId,
            bool coordinatorOnly = false)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("User ID is required.");

            var membership =
                await _membershipRepository.GetByOrganizationAndUserAsync(
                    organizationId, userId);

            if (membership == null || !membership.IsActive)
                throw new UnauthorizedAccessException(
                    "You are not an active member of this organization.");

            if (coordinatorOnly &&
                membership.Role != OrganizationRole.Coordinator &&
                membership.Role != OrganizationRole.Admin)
            {
                throw new UnauthorizedAccessException(
                    "Only organization coordinators or administrators can perform this action.");
            }

            return organizationId;
        }
    }
}