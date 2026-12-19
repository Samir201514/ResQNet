namespace ResQNet.BLL.DTOs.ResourceItem
{
    public class ResourceItemResponseDto
    {
        public int Id { get; set; }
        public int OrganizationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
    }
}