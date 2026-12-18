using AutoMapper;
using ResQNet.BLL.DTOs.ResourceItem;
using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.BLL.Services
{
    public class ResourceItemService : IResourceItemService
    {
        private readonly IResourceItemRepository _repository;
        private readonly IMapper _mapper;

        public ResourceItemService(IResourceItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResourceItemResponseDto> CreateAsync(CreateResourceItemDto dto, int organizationId)
        {
            if (dto.AvailableQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            var resourceItem = _mapper.Map<ResourceItem>(dto);
            resourceItem.OrganizationId = organizationId;

            await _repository.AddAsync(resourceItem);
            await _repository.SaveChangesAsync();

            return _mapper.Map<ResourceItemResponseDto>(resourceItem);
        }

        public async Task<IEnumerable<ResourceItemResponseDto>> GetByOrganizationAsync(int organizationId)
        {
            var resources = await _repository.GetByOrganizationAsync(organizationId);
            return _mapper.Map<IEnumerable<ResourceItemResponseDto>>(resources);
        }

        public async Task<ResourceItemResponseDto?> GetByIdAsync(int id, int organizationId)
        {
            var resource = await _repository.GetByIdAsync(id);
            if (resource == null || resource.OrganizationId != organizationId)
                return null;

            return _mapper.Map<ResourceItemResponseDto>(resource);
        }

        public async Task<ResourceItemResponseDto?> UpdateAsync(int id, UpdateResourceItemDto dto, int organizationId)
        {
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