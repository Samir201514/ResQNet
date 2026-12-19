using AutoMapper;
using ResQNet.BLL.DTOs.Delivery;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Enums;
using ResQNet.DAL.Interfaces;

namespace ResQNet.BLL.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly IDeliveryRepository _deliveryRepository;
        private readonly IMapper _mapper;
        private readonly IOrganizationAccessService _organizationAccess;

        public DeliveryService(
            IDeliveryRepository deliveryRepository,
            IMapper mapper,
            IOrganizationAccessService organizationAccess)
        {
            _deliveryRepository = deliveryRepository;
            _mapper = mapper;
            _organizationAccess = organizationAccess;
        }

        public async Task<DeliveryResponseDto?> GetByIdAsync(int id, int organizationId, string userId)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(id);

            if (delivery == null)
                return null;

            var request = delivery.ResourceAllocation.EmergencyRequest;

            if (request.DisasterEvent.OrganizationId != organizationId)
                return null;

            var isRequester = request.RequesterUserId == userId;

            if (!isRequester)
            {
                await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                    userId, organizationId, coordinatorOnly: true);
            }

            return _mapper.Map<DeliveryResponseDto>(delivery);
        }

        public async Task<DeliveryResponseDto> ConfirmDeliveryAsync(
            int deliveryId,
            string? deliveryNote,
            int organizationId,
            string userId)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);

            if (delivery == null)
                throw new KeyNotFoundException("Delivery not found.");

            var request = delivery.ResourceAllocation.EmergencyRequest;

            if (request.DisasterEvent.OrganizationId != organizationId)
                throw new UnauthorizedAccessException("You cannot access deliveries belonging to another organization.");

            var isRequester = request.RequesterUserId == userId;

            if (!isRequester)
            {
                await _organizationAccess.GetAuthorizedOrganizationIdAsync(
                    userId, organizationId, coordinatorOnly: true);
            }

            if (delivery.DeliveredAtUtc != null)
                throw new InvalidOperationException("Delivery is already confirmed.");

            if (deliveryNote?.Length > 500)
                throw new ArgumentException("Delivery note cannot exceed 500 characters.");

            delivery.DeliveredAtUtc = DateTimeOffset.UtcNow;
            delivery.DeliveryNote = deliveryNote;
            request.Status = RequestStatus.Fulfilled;

            await _deliveryRepository.SaveChangesAsync();

            return _mapper.Map<DeliveryResponseDto>(delivery);
        }
    }
}