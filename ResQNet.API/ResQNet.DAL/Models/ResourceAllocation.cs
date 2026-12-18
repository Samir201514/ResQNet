namespace ResQNet.DAL.Models
{
    public class ResourceAllocation
    {
        public int Id { get; set; }
        public int EmergencyRequestId { get; set; }
        public int Quantity { get; set; }
        public string AllocatedByUserId { get; set; } = string.Empty;
        public DateTimeOffset AllocatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

        // TODO (Uncomment after Member 2 merges EmergencyRequest model)
        // public EmergencyRequest EmergencyRequest { get; set; } = null!;

        // TODO (Uncomment after Member 1 merges ApplicationUser model)
        // public ApplicationUser AllocatedBy { get; set; } = null!;

        // One allocation can have at most one delivery
        public Delivery? Delivery { get; set; }
    }
}