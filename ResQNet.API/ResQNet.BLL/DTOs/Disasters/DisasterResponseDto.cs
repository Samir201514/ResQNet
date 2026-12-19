using System;
using System.Collections.Generic;
using System.Text;
namespace ResQNet.BLL.DTOs.Disasters
{
    public class DisasterResponseDto
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTimeOffset OccurredAtUtc { get; set; }

        public bool IsPublished { get; set; }
    }
}