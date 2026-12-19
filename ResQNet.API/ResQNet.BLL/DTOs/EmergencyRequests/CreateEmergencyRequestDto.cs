using System.ComponentModel.DataAnnotations;

namespace ResQNet.BLL.DTOs.EmergencyRequests
{
    public class CreateEmergencyRequestDto
    {
        [Range(1, int.MaxValue)]
        public int DisasterEventId { get; set; }

        [Range(1, int.MaxValue)]
        public int ResourceItemId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [StringLength(500)]
        [RegularExpression(@".*\S.*", ErrorMessage = "Delivery address cannot contain only whitespace.")]
        public string DeliveryAddress { get; set; } = string.Empty;
    }
}