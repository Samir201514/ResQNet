using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class RequestValidationService : IRequestValidationService
    {
        private readonly IResourceItemRepository _resourceItemRepository;
        private readonly IMembershipRepository _membershipRepository;

        public RequestValidationService(
            IResourceItemRepository resourceItemRepository,
            IMembershipRepository membershipRepository)
        {
            _resourceItemRepository = resourceItemRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> ResourceBelongsToOrganizationAsync(
            int resourceItemId,
            int organizationId)
        {
            var resource = await _resourceItemRepository.GetByIdAsync(
                resourceItemId);

            return resource != null &&
                   resource.OrganizationId == organizationId;
        }

        public async Task<bool> IsActiveResponderAsync(
            int membershipId,
            int organizationId)
        {
            var membership = await _membershipRepository.GetByIdAsync(
                membershipId);

            return membership != null &&
                   membership.OrganizationId == organizationId &&
                   membership.IsActive &&
                   membership.Role == OrganizationRole.Responder;
        }
    }
}
