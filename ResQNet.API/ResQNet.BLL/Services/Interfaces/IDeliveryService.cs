using ResQNet.BLL.DTOs.Delivery;

namespace ResQNet.BLL.Services.Interfaces
{
    public interface IDeliveryService
    {
        Task<DeliveryResponseDto?> GetByIdAsync(int id, int organizationId);
        Task<DeliveryResponseDto> ConfirmDeliveryAsync(int deliveryId, string? deliveryNote, int organizationId);
    }
}