namespace ResQNet.BLL.DTOs.Delivery
{
    public class DeliveryResponseDto
    {
        public int Id { get; set; }
        public int ResourceAllocationId { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset? DeliveredAtUtc { get; set; }
        public string? DeliveryNote { get; set; }
    }
}