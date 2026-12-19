using ResQNet.BLL.Interfaces;
using System.Security.Claims;

namespace ResQNet.API.Authorization
{
    public class OrganizationContext : IOrganizationContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOrganizationAccessService _organizationAccess;

        public OrganizationContext(
            IHttpContextAccessor httpContextAccessor,
            IOrganizationAccessService organizationAccess)
        {
            _httpContextAccessor = httpContextAccessor;
            _organizationAccess = organizationAccess;
        }

        public async Task<int> GetAuthorizedOrganizationIdAsync(
            int organizationId,
            bool coordinatorOnly = false)
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null || user.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("User ID claim is missing.");

            return await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                userId, organizationId, coordinatorOnly);
        }
    }
}