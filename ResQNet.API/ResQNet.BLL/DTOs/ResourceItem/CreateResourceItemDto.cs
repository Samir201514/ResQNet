namespace ResQNet.BLL.DTOs.ResourceItem
{
    public class CreateResourceItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
    }
}