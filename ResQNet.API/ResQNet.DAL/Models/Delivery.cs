namespace ResQNet.DAL.Models
{
    public class Delivery
    {
        public int Id { get; set; }
        public int ResourceAllocationId { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeliveredAtUtc { get; set; }
        public string? DeliveryNote { get; set; }

        public ResourceAllocation ResourceAllocation { get; set; } = null!;
    }
}