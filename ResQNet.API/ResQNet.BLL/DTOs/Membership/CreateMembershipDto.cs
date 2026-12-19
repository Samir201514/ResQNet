using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ResQNet.BLL.DTOs.Membership
{
    public class CreateMembershipDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [EnumDataType(typeof(OrganizationRole))]
        public OrganizationRole Role { get; set; }
    }
}