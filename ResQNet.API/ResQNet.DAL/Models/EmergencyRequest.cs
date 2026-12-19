using ResQNet.DAL.Enums;

namespace ResQNet.DAL.Models
{
    public class EmergencyRequest
    {
        public int Id { get; set; }

        public int DisasterEventId { get; set; }

        public string RequesterUserId { get; set; } = string.Empty;

        public int ResourceItemId { get; set; }

        public int Quantity { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public RequestStatus Status { get; set; } = RequestStatus.Submitted;

        public DateTimeOffset CreatedAtUtc { get; set; }
            = DateTimeOffset.UtcNow;

        public DisasterEvent DisasterEvent { get; set; } = null!;

        // TODO: Uncomment after Member 1 merges ApplicationUser.
        // public ApplicationUser Requester { get; set; } = null!;

        // TODO: Uncomment after Member 3 merges ResourceItem.
        // public ResourceItem ResourceItem { get; set; } = null!;

        public RequestAssignment? Assignment { get; set; }
    }
}