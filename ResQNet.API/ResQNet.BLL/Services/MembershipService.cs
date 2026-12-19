using Microsoft.AspNetCore.Identity;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public MembershipService(
            IMembershipRepository membershipRepository,
            UserManager<ApplicationUser> userManager)
        {
            _membershipRepository = membershipRepository;
            _userManager = userManager;
        }

        private async Task EnsureAdminAsync(int organizationId, string userId)
        {
            var membership =
                await _membershipRepository.GetByOrganizationAndUserAsync(
                    organizationId,
                    userId);

            if (membership == null ||
                !membership.IsActive ||
                membership.Role != OrganizationRole.Admin)
            {
                throw new UnauthorizedAccessException("Only active organization administrators can manage members.");
            }
        }

        public async Task<OrganizationMembership> AddAsync(
            int organizationId,
            string actorUserId,
            string email,
            OrganizationRole role)
        {
            await EnsureAdminAsync(organizationId, actorUserId);

            if (!Enum.IsDefined(typeof(OrganizationRole), role))
                throw new ArgumentException("Invalid organization role.");

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                throw new KeyNotFoundException("No registered user exists with this email.");

            var existing =
                await _membershipRepository.GetByOrganizationAndUserAsync(
                    organizationId,
                    user.Id);

            if (existing != null)
            {
                if (existing.IsActive)
                    throw new InvalidOperationException("User is already a member of this organization.");

                existing.Role = role;
                existing.IsActive = true;
                existing.JoinedAtUtc = DateTimeOffset.UtcNow;

                return await _membershipRepository.UpdateAsync(existing);
            }

            var membership = new OrganizationMembership
            {
                OrganizationId = organizationId,
                UserId = user.Id,
                Role = role,
                JoinedAtUtc = DateTimeOffset.UtcNow,
                IsActive = true
            };

            return await _membershipRepository.CreateAsync(membership);
        }

        public async Task<List<OrganizationMembership>> GetMembersAsync(
            int organizationId,
            string actorUserId)
        {
            var actorMembership =
                await _membershipRepository.GetByOrganizationAndUserAsync(
                    organizationId,
                    actorUserId);

            if (actorMembership == null || !actorMembership.IsActive)
                throw new UnauthorizedAccessException("You are not a member of this organization.");

            return await _membershipRepository.GetByOrganizationIdAsync(
                organizationId);
        }

        public async Task<OrganizationMembership> UpdateRoleAsync(
            int organizationId,
            int membershipId,
            string actorUserId,
            OrganizationRole role)
        {
            var target =
                await _membershipRepository.GetByIdAsync(membershipId);

            if (target == null)
                throw new KeyNotFoundException("Membership not found.");

            
            if (target.OrganizationId != organizationId)
                throw new KeyNotFoundException("Membership not found.");

            await EnsureAdminAsync(organizationId, actorUserId);

            if (!Enum.IsDefined(typeof(OrganizationRole), role))
                throw new ArgumentException("Invalid organization role.");

            if (!target.IsActive)
                throw new InvalidOperationException("Cannot update an inactive membership.");

            if (target.Role == OrganizationRole.Admin &&
                role != OrganizationRole.Admin &&
                await _membershipRepository.CountActiveAdminsAsync(
                    organizationId) <= 1)
            {
                throw new InvalidOperationException("An organization must have at least one active administrator.");
            }

            target.Role = role;

            return await _membershipRepository.UpdateAsync(target);
        }

        public async Task RemoveAsync(
            int organizationId,
            int membershipId,
            string actorUserId)
        {
            var target =
                await _membershipRepository.GetByIdAsync(membershipId);

            if (target == null)
                throw new KeyNotFoundException("Membership not found.");

            if (target.OrganizationId != organizationId)
                throw new KeyNotFoundException("Membership not found.");

            await EnsureAdminAsync(organizationId, actorUserId);

            if (!target.IsActive)
                throw new InvalidOperationException("Membership is already inactive.");

            if (target.Role == OrganizationRole.Admin &&
                await _membershipRepository.CountActiveAdminsAsync(
                    organizationId) <= 1)
            {
                throw new InvalidOperationException("You cannot remove the last active administrator.");
            }

            target.IsActive = false;

            await _membershipRepository.UpdateAsync(target);
        }
    }
}