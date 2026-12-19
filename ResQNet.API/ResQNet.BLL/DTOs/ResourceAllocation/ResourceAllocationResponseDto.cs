namespace ResQNet.BLL.DTOs.ResourceAllocation
{
    public class ResourceAllocationResponseDto
    {
        public int Id { get; set; }
        public int EmergencyRequestId { get; set; }
        public int Quantity { get; set; }
        public string AllocatedByUserId { get; set; } = string.Empty;
        public DateTimeOffset AllocatedAtUtc { get; set; }
    }
}