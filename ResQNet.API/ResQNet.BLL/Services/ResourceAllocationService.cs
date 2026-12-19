using AutoMapper;
using ResQNet.BLL.DTOs.ResourceAllocation;
using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.BLL.Services
{
    public class ResourceAllocationService : IResourceAllocationService
    {
        private readonly IResourceAllocationRepository _allocationRepository;
        private readonly IMapper _mapper;

        public ResourceAllocationService(IResourceAllocationRepository allocationRepository, IMapper mapper)
        {
            _allocationRepository = allocationRepository;
            _mapper = mapper;
        }

        public async Task<ResourceAllocationResponseDto> AllocateAsync(AllocateResourceDto dto, string allocatedByUserId, int organizationId)
        {
            if (dto.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var existing = await _allocationRepository.GetByRequestIdAsync(dto.EmergencyRequestId);
            if (existing != null)
                throw new InvalidOperationException("Resources have already been allocated for this request.");

            var allocation = new ResourceAllocation
            {
                EmergencyRequestId = dto.EmergencyRequestId,
                Quantity = dto.Quantity,
                AllocatedByUserId = allocatedByUserId,
                AllocatedAtUtc = DateTimeOffset.UtcNow
            };

            await _allocationRepository.AddAsync(allocation);
            await _allocationRepository.SaveChangesAsync();

            return _mapper.Map<ResourceAllocationResponseDto>(allocation);
        }

        public async Task<ResourceAllocationResponseDto?> GetByRequestIdAsync(int emergencyRequestId, int organizationId)
        {
            var allocation = await _allocationRepository.GetByRequestIdAsync(emergencyRequestId);
            if (allocation == null)
                return null;

            return _mapper.Map<ResourceAllocationResponseDto>(allocation);
        }
    }
}