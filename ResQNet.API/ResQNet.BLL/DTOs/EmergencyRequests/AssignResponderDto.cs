using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace ResQNet.BLL.DTOs.EmergencyRequests
{
    public class AssignResponderDto
    {
        [Range(1, int.MaxValue)]
        public int ResponderMembershipId { get; set; }
    }
}