using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IMembershipRepository _membershipRepository;

        public OrganizationService(
            IOrganizationRepository organizationRepository,
            IMembershipRepository membershipRepository)
        {
            _organizationRepository = organizationRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<Organization> CreateAsync(
            string userId,
            string name,
            string? description,
            string? country)
        {
            var organization = new Organization
            {
                Name = name,
                Description = description,
                Country = country,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                CreatedByUserId = userId
            };

            var membership = new OrganizationMembership
            {
                UserId = userId,
                Role = OrganizationRole.Admin,
                JoinedAtUtc = DateTimeOffset.UtcNow,
                IsActive = true
            };

            return await _organizationRepository.CreateWithAdminAsync(organization, membership);
        }

        public async Task<Organization> GetByIdAsync(int organizationId, string userId)
        {
            var membership =
                await _membershipRepository.GetByOrganizationAndUserAsync(organizationId, userId);

            if (membership == null || !membership.IsActive)
                throw new UnauthorizedAccessException( "You are not a member of this organization.");

            var organization =
                await _organizationRepository.GetByIdAsync(organizationId);

            return organization ??
                throw new KeyNotFoundException("Organization not found.");
        }

        public async Task<List<Organization>> GetMyOrganizationsAsync(string userId)
        {
            return await _organizationRepository.GetByUserIdAsync(userId);
        }

        public async Task<Organization> UpdateAsync(
            int organizationId,
            string userId,
            string name,
            string? description,
            string? country)
        {
            var membership =
                await _membershipRepository.GetByOrganizationAndUserAsync(
                    organizationId,
                    userId);

            if (membership == null ||
                !membership.IsActive ||
                membership.Role != OrganizationRole.Admin)
            {
                throw new UnauthorizedAccessException(
                    "Only organization administrators can update organization details.");
            }

            var organization =
                await _organizationRepository.GetByIdAsync(organizationId);

            if (organization == null)
                throw new KeyNotFoundException("Organization not found.");

            organization.Name = name;
            organization.Description = description;
            organization.Country = country;

            return await UpdateOrganizationAsync(organization);
        }

        private async Task<Organization> UpdateOrganizationAsync(Organization organization)
        {
            return await _organizationRepository.UpdateAsync(organization);
        }
    }
}