using AutoMapper;
using ResQNet.BLL.DTOs.Disasters;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class DisasterService : IDisasterService
    {
        private readonly IDisasterRepository _repository;
        private readonly IMapper _mapper;
        private readonly IOrganizationAccessService _organizationAccess;

        public DisasterService(
            IDisasterRepository repository,
            IMapper mapper,
            IOrganizationAccessService organizationAccess)
        {
            _repository = repository;
            _mapper = mapper;
            _organizationAccess = organizationAccess;
        }

        public async Task<DisasterResponseDto> CreateAsync(
            CreateDisasterDto dto,
            string userId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                userId, organizationId, coordinatorOnly: true);

            if (dto.OccurredAtUtc == null || dto.OccurredAtUtc == default)
                throw new InvalidOperationException("Occurrence date is required.");

            var disaster = new DisasterEvent
            {
                OrganizationId = organizationId,
                Title = dto.Title,
                Location = dto.Location,
                Description = dto.Description,
                OccurredAtUtc = dto.OccurredAtUtc.Value,
                IsPublished = false
            };

            await _repository.AddAsync(disaster);
            await _repository.SaveChangesAsync();

            return _mapper.Map<DisasterResponseDto>(disaster);
        }

        public async Task<DisasterResponseDto?> GetByIdAsync(int id)
        {
            var disaster = await _repository.GetByIdAsync(id);

            if (disaster == null)
                return null;

            return _mapper.Map<DisasterResponseDto>(disaster);
        }

        public async Task<List<DisasterResponseDto>> GetByOrganizationAsync(string userId, int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(userId, organizationId);

            var disasters = await _repository.GetByOrganizationAsync(organizationId);

            return _mapper.Map<List<DisasterResponseDto>>(disasters);
        }

        public async Task<List<DisasterResponseDto>> GetPublishedAsync()
        {
            var disasters = await _repository.GetPublishedAsync();

            return _mapper.Map<List<DisasterResponseDto>>(disasters);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDisasterDto dto, string userId, int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(userId, organizationId, coordinatorOnly: true);

            var disaster = await _repository.GetByIdAsync(id);

            if (disaster == null)
                return false;

            if (disaster.OrganizationId != organizationId)
                throw new UnauthorizedAccessException();

            if (disaster.IsPublished)
                throw new InvalidOperationException("Published disasters cannot be updated.");

            if (dto.OccurredAtUtc == null || dto.OccurredAtUtc == default)
                throw new InvalidOperationException("Occurrence date is required.");

            _mapper.Map(dto, disaster);

            disaster.OccurredAtUtc = dto.OccurredAtUtc.Value;

            await _repository.UpdateAsync(disaster);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PublishAsync(int id, string userId, int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(userId, organizationId, coordinatorOnly: true);

            var disaster = await _repository.GetByIdAsync(id);

            if (disaster == null)
                return false;

            if (disaster.OrganizationId != organizationId)
                throw new UnauthorizedAccessException();

            if (disaster.IsPublished)
                throw new InvalidOperationException("Disaster is already published.");

            disaster.IsPublished = true;

            await _repository.UpdateAsync(disaster);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}