using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.DTOs.Organization
{
    public class OrganizationDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Country { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; }
    }
}