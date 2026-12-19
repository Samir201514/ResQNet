using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Models
{
    public class OrganizationMembership
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public OrganizationRole Role { get; set; }

        public DateTimeOffset JoinedAtUtc { get; set; }

        public bool IsActive { get; set; } = true;

        public Organization Organization { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;
    }
}
