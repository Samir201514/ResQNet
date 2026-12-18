using System;
using System.Collections.Generic;
using System.Text;
using ResQNet.DAL.Enums;

namespace ResQNet.BLL.DTOs.EmergencyRequests
{
    public class EmergencyRequestResponseDto
    {
        public int Id { get; set; }

        public int DisasterEventId { get; set; }

        public string RequesterUserId { get; set; } = string.Empty;

        public int ResourceItemId { get; set; }

        public int Quantity { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public RequestStatus Status { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; }
    }
}