namespace ResQNet.DAL.Models
{
    public class ResourceItem
    {
        public int Id { get; set; }
        public int OrganizationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public Organization Organization { get; set; } = null!;
    }
}