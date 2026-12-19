using AutoMapper;
using ResQNet.BLL.DTOs.Delivery;
using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL.Repositories.Interfaces;

namespace ResQNet.BLL.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly IDeliveryRepository _deliveryRepository;
        private readonly IMapper _mapper;

        public DeliveryService(IDeliveryRepository deliveryRepository, IMapper mapper)
        {
            _deliveryRepository = deliveryRepository;
            _mapper = mapper;
        }

        public async Task<DeliveryResponseDto?> GetByIdAsync(int id, int organizationId)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(id);
            if (delivery == null)
                return null;

            return _mapper.Map<DeliveryResponseDto>(delivery);
        }

        public async Task<DeliveryResponseDto> ConfirmDeliveryAsync(int deliveryId, string? deliveryNote, int organizationId)
        {
            var delivery = await _deliveryRepository.GetByIdAsync(deliveryId);
            if (delivery == null)
                throw new KeyNotFoundException("Delivery not found.");

            if (delivery.DeliveredAtUtc != null)
                throw new InvalidOperationException("Delivery is already confirmed.");

            delivery.DeliveredAtUtc = DateTimeOffset.UtcNow;
            delivery.DeliveryNote = deliveryNote;

            await _deliveryRepository.SaveChangesAsync();

            return _mapper.Map<DeliveryResponseDto>(delivery);
        }
    }
}