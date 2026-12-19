namespace ResQNet.DAL.Models
{
    public class ResourceAllocation
    {
        public int Id { get; set; }
        public int EmergencyRequestId { get; set; }
        public int Quantity { get; set; }
        public string AllocatedByUserId { get; set; } = string.Empty;
        public DateTimeOffset AllocatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public EmergencyRequest EmergencyRequest { get; set; } = null!;
        public ApplicationUser AllocatedBy { get; set; } = null!;
        public Delivery? Delivery { get; set; }
    }
}