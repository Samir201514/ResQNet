using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;
using System.Security.Claims;

namespace ResQNet.API.Authorization
{
    public class OrganizationContext : IOrganizationContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMembershipRepository _membershipRepository;

        public OrganizationContext(
            IHttpContextAccessor httpContextAccessor,
            IMembershipRepository membershipRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _membershipRepository = membershipRepository;
        }

        public async Task<int> GetAuthorizedOrganizationIdAsync(int organizationId, bool coordinatorOnly = false)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null || user.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("User ID claim is missing.");

            var membership =
                await _membershipRepository.GetByOrganizationAndUserAsync(organizationId, userId);

            if (membership == null || !membership.IsActive)
                throw new UnauthorizedAccessException("You are not an active member of this organization.");

            if (coordinatorOnly &&
                membership.Role != OrganizationRole.Coordinator &&
                membership.Role != OrganizationRole.Admin)
            {
                throw new UnauthorizedAccessException("Only organization coordinators or administrators can perform this action.");
            }

            return organizationId;
        }
    }
}