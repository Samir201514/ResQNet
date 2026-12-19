using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.DTOs.Membership
{
    public class MembershipDto
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public OrganizationRole Role { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset JoinedAtUtc { get; set; }
    }
}