using ResQNet.BLL.DTOs.EmergencyRequests;

namespace ResQNet.BLL.Interfaces
{
    public interface IEmergencyRequestService
    {
        Task<EmergencyRequestResponseDto> CreateAsync(
            CreateEmergencyRequestDto dto,
            string requesterUserId);

        Task<EmergencyRequestResponseDto?> GetByIdAsync(
            int id, string userId, int? organizationId);

        Task<List<EmergencyRequestResponseDto>> GetMyRequestsAsync(
            string requesterUserId);

        Task<bool> VerifyAsync(int id, string userId, int organizationId);

        Task<bool> AssignAsync(
            int id,
            AssignResponderDto dto,
            string assignedByUserId,
            int organizationId);
    }
}