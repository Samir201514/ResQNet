using AutoMapper;
using ResQNet.BLL.DTOs.Disasters;
using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.BLL.Services
{
    public class DisasterService : IDisasterService
    {
        private readonly IDisasterRepository _repository;
        private readonly IMapper _mapper;

        public DisasterService(
            IDisasterRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<DisasterResponseDto> CreateAsync(
            CreateDisasterDto dto, int organizationId)
        {
            if (dto.OccurredAtUtc == default)
                throw new InvalidOperationException(
                    "Occurrence date is required.");

            var disaster = new DisasterEvent
            {
                OrganizationId = organizationId,
                Title = dto.Title,
                Location = dto.Location,
                Description = dto.Description,
                OccurredAtUtc = dto.OccurredAtUtc,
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

        public async Task<List<DisasterResponseDto>>
            GetByOrganizationAsync(int organizationId)
        {
            var disasters = await _repository
                .GetByOrganizationAsync(organizationId);

            return _mapper.Map<List<DisasterResponseDto>>(disasters);
        }

        public async Task<List<DisasterResponseDto>> GetPublishedAsync()
        {
            var disasters = await _repository.GetPublishedAsync();

            return _mapper.Map<List<DisasterResponseDto>>(disasters);
        }

        public async Task<bool> UpdateAsync(
            int id, UpdateDisasterDto dto, int organizationId)
        {
            var disaster = await _repository.GetByIdAsync(id);

            if (disaster == null)
                return false;

            if (disaster.OrganizationId != organizationId)
                throw new UnauthorizedAccessException();

            if (disaster.IsPublished)
                throw new InvalidOperationException(
                    "Published disasters cannot be updated.");

            if (dto.OccurredAtUtc == default)
                throw new InvalidOperationException(
                    "Occurrence date is required.");

            _mapper.Map(dto, disaster);

            await _repository.UpdateAsync(disaster);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PublishAsync(
            int id, int organizationId)
        {
            var disaster = await _repository.GetByIdAsync(id);

            if (disaster == null)
                return false;

            if (disaster.OrganizationId != organizationId)
                throw new UnauthorizedAccessException();

            if (disaster.IsPublished)
                throw new InvalidOperationException(
                    "Disaster is already published.");

            disaster.IsPublished = true;

            await _repository.UpdateAsync(disaster);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}