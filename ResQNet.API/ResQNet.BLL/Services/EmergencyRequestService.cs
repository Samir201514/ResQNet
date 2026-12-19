using AutoMapper;
using ResQNet.BLL.DTOs.EmergencyRequests;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Enums;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class EmergencyRequestService : IEmergencyRequestService
    {
        private readonly IEmergencyRequestRepository _requestRepository;
        private readonly IDisasterRepository _disasterRepository;
        private readonly IRequestAssignmentRepository _assignmentRepository;
        private readonly IRequestValidationService _validationService;
        private readonly IOrganizationAccessService _organizationAccess;
        private readonly IMapper _mapper;

        public EmergencyRequestService(
            IEmergencyRequestRepository requestRepository,
            IDisasterRepository disasterRepository,
            IRequestAssignmentRepository assignmentRepository,
            IRequestValidationService validationService,
            IOrganizationAccessService organizationAccess,
            IMapper mapper)
        {
            _requestRepository = requestRepository;
            _disasterRepository = disasterRepository;
            _assignmentRepository = assignmentRepository;
            _validationService = validationService;
            _organizationAccess = organizationAccess;
            _mapper = mapper;
        }

        public async Task<EmergencyRequestResponseDto> CreateAsync(
            CreateEmergencyRequestDto dto,
            string requesterUserId)
        {
            var disaster = await _disasterRepository
                .GetByIdAsync(dto.DisasterEventId);

            if (disaster == null || !disaster.IsPublished)
                throw new InvalidOperationException("Disaster does not exist or is not published.");

            if (dto.Quantity <= 0)
                throw new InvalidOperationException("Quantity must be greater than zero.");

            if (string.IsNullOrWhiteSpace(dto.DeliveryAddress))
                throw new InvalidOperationException("Delivery address is required.");

            if (!await _validationService
                .ResourceBelongsToOrganizationAsync(
                    dto.ResourceItemId, disaster.OrganizationId))
            {
                throw new InvalidOperationException("Invalid resource item.");
            }

            var request = new EmergencyRequest
            {
                DisasterEventId = dto.DisasterEventId,
                RequesterUserId = requesterUserId,
                ResourceItemId = dto.ResourceItemId,
                Quantity = dto.Quantity,
                DeliveryAddress = dto.DeliveryAddress.Trim(),
                Status = RequestStatus.Submitted,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            await _requestRepository.AddAsync(request);
            await _requestRepository.SaveChangesAsync();

            return _mapper.Map<EmergencyRequestResponseDto>(request);
        }

        public async Task<EmergencyRequestResponseDto?> GetByIdAsync(
            int id,
            string userId,
            int? organizationId)
        {
            var request = await _requestRepository.GetByIdAsync(id);

            if (request == null)
                return null;

            if (request.RequesterUserId != userId)
            {
                if (!organizationId.HasValue ||
                    organizationId.Value != request.DisasterEvent.OrganizationId)
                {
                    throw new UnauthorizedAccessException();
                }

                await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                    userId, organizationId.Value);
            }

            return _mapper.Map<EmergencyRequestResponseDto>(request);
        }

        public async Task<List<EmergencyRequestResponseDto>>
            GetMyRequestsAsync(string requesterUserId)
        {
            var requests = await _requestRepository
                .GetByRequesterAsync(requesterUserId);

            return _mapper.Map<List<EmergencyRequestResponseDto>>(requests);
        }

        public async Task<bool> VerifyAsync(
            int id,
            string userId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(userId, organizationId);

            var request = await _requestRepository.GetByIdAsync(id);

            if (request == null)
                return false;

            if (request.DisasterEvent.OrganizationId != organizationId)
                throw new UnauthorizedAccessException();

            if (request.Status != RequestStatus.Submitted)
                throw new InvalidOperationException("Only submitted requests can be verified.");

            request.Status = RequestStatus.Verified;

            await _requestRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AssignAsync(
            int id,
            AssignResponderDto dto,
            string assignedByUserId,
            int organizationId)
        {
            await _organizationAccess.GetAuthorizedOrganizationIdAsync(assignedByUserId, organizationId, coordinatorOnly: true);

            var request = await _requestRepository.GetByIdAsync(id);

            if (request == null)
                return false;

            if (request.DisasterEvent.OrganizationId != organizationId)
                throw new UnauthorizedAccessException();

            if (request.Status != RequestStatus.Verified ||
                request.Assignment != null)
            {
                throw new InvalidOperationException("Request cannot be assigned.");
            }

            if (!await _validationService.IsActiveResponderAsync(
                dto.ResponderMembershipId, organizationId))
            {
                throw new InvalidOperationException("Invalid responder membership.");
            }

            var assignment = new RequestAssignment
            {
                EmergencyRequestId = id,
                ResponderMembershipId = dto.ResponderMembershipId,
                AssignedByUserId = assignedByUserId,
                AssignedAtUtc = DateTimeOffset.UtcNow
            };

            await _assignmentRepository.AddAsync(assignment);

            request.Status = RequestStatus.Assigned;

            await _assignmentRepository.SaveChangesAsync();

            return true;
        }
    }
}