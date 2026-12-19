using ResQNet.BLL.DTOs.Delivery;

namespace ResQNet.BLL.Interfaces
{
    public interface IDeliveryService
    {
        Task<DeliveryResponseDto?> GetByIdAsync(int id, int organizationId, string userId);

        Task<DeliveryResponseDto> ConfirmDeliveryAsync(int deliveryId, string? deliveryNote, int organizationId, string userId);
    }
}