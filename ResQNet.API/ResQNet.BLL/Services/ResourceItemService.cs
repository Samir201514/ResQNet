using AutoMapper;
using ResQNet.BLL.DTOs.ResourceItem;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class ResourceItemService : IResourceItemService
    {
        private readonly IResourceItemRepository _repository;
        private readonly IMapper _mapper;
        private readonly IOrganizationAccessService _organizationAccess;

        public ResourceItemService(
            IResourceItemRepository repository,
            IMapper mapper,
            IOrganizationAccessService organizationAccess)
        {
            _repository = repository;
            _mapper = mapper;
            _organizationAccess = organizationAccess;
        }

        public async Task<ResourceItemResponseDto> CreateAsync(
            CreateResourceItemDto dto,
            string userId,
            int organizationId)
        {
            var authorizedOrganizationId = await _organizationAccess
                .GetAuthorizedOrganizationIdAsync(
                    userId, organizationId, coordinatorOnly: true);

            if (dto.AvailableQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            var resourceItem = _mapper.Map<ResourceItem>(dto);
            resourceItem.OrganizationId = authorizedOrganizationId;

            await _repository.AddAsync(resourceItem);
            await _repository.SaveChangesAsync();

            return _mapper.Map<ResourceItemResponseDto>(resourceItem);
        }

        public async Task<IEnumerable<ResourceItemResponseDto>> GetByOrganizationAsync(
            string userId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                userId, organizationId);

            var resources = await _repository.GetByOrganizationAsync(organizationId);
            return _mapper.Map<IEnumerable<ResourceItemResponseDto>>(resources);
        }

        public async Task<ResourceItemResponseDto?> GetByIdAsync(
            int id,
            string userId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                userId, organizationId);

            var resource = await _repository.GetByIdAsync(id);

            if (resource == null || resource.OrganizationId != organizationId)
                return null;

            return _mapper.Map<ResourceItemResponseDto>(resource);
        }

        public async Task<ResourceItemResponseDto?> UpdateAsync(
            int id,
            UpdateResourceItemDto dto,
            string userId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                userId, organizationId, coordinatorOnly: true);

            var resource = await _repository.GetByIdAsync(id);

            if (resource == null || resource.OrganizationId != organizationId)
                return null;

            resource.Name = dto.Name;
            resource.Unit = dto.Unit;

            _repository.Update(resource);
            await _repository.SaveChangesAsync();

            return _mapper.Map<ResourceItemResponseDto>(resource);
        }
    }
}