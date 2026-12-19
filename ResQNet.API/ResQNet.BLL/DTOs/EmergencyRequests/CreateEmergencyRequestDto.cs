using System;
using System.Collections.Generic;
using System.Text;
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
        public string DeliveryAddress { get; set; } = string.Empty;
    }
}