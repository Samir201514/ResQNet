using AutoMapper;
using ResQNet.BLL.DTOs.ResourceAllocation;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Enums;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class ResourceAllocationService : IResourceAllocationService
    {
        private readonly IResourceAllocationRepository _allocationRepository;
        private readonly IMapper _mapper;
        private readonly IOrganizationAccessService _organizationAccess;

        public ResourceAllocationService(
            IResourceAllocationRepository allocationRepository,
            IMapper mapper,
            IOrganizationAccessService organizationAccess)
        {
            _allocationRepository = allocationRepository;
            _mapper = mapper;
            _organizationAccess = organizationAccess;
        }

        public async Task<ResourceAllocationResponseDto> AllocateAsync(
            AllocateResourceDto dto,
            string allocatedByUserId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                allocatedByUserId, organizationId, coordinatorOnly: true);

            if (dto.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var request = await _allocationRepository.GetEmergencyRequestByIdAsync(dto.EmergencyRequestId);

            if (request == null)
                throw new KeyNotFoundException("Emergency request not found.");

            if (request.DisasterEvent.OrganizationId != organizationId)
                throw new UnauthorizedAccessException("This emergency request does not belong to your organization.");

            if (request.Status != RequestStatus.Assigned)
                throw new InvalidOperationException("Only assigned emergency requests can receive resource allocations.");

            if (dto.Quantity > request.Quantity)
                throw new InvalidOperationException("Allocation quantity cannot exceed the requested quantity.");

            if (request.ResourceItem.OrganizationId != organizationId)
                throw new UnauthorizedAccessException("This resource item does not belong to your organization.");

            if (request.ResourceItem.AvailableQuantity < dto.Quantity)
                throw new InvalidOperationException("Insufficient resource inventory.");

            var existing = await _allocationRepository.GetByRequestIdAsync(
                dto.EmergencyRequestId);

            if (existing != null)
                throw new InvalidOperationException("Resources have already been allocated for this request.");

            var allocation = new ResourceAllocation
            {
                EmergencyRequestId = dto.EmergencyRequestId,
                Quantity = dto.Quantity,
                AllocatedByUserId = allocatedByUserId,
                AllocatedAtUtc = DateTimeOffset.UtcNow,
                EmergencyRequest = request
            };

            await _allocationRepository.CreateAllocationTransactionAsync(
                allocation,
                request,
                request.ResourceItem,
                dto.Quantity);

            return _mapper.Map<ResourceAllocationResponseDto>(allocation);
        }

        public async Task<ResourceAllocationResponseDto?> GetByRequestIdAsync(
            int emergencyRequestId,
            string userId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(userId, organizationId);

            var allocation = await _allocationRepository.GetByRequestIdAsync(emergencyRequestId);

            if (allocation == null)
                return null;

            if (allocation.EmergencyRequest.DisasterEvent.OrganizationId != organizationId)
                return null;

            return _mapper.Map<ResourceAllocationResponseDto>(allocation);
        }
    }
}