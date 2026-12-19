using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Models
{
    public class Organization
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Country { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; }

        public string CreatedByUserId { get; set; } = string.Empty;

        public ApplicationUser CreatedByUser { get; set; } = null!;

        public ICollection<OrganizationMembership> Memberships { get; set; } = new List<OrganizationMembership>();
    }
}
