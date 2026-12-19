using System.ComponentModel.DataAnnotations;

namespace ResQNet.BLL.DTOs.Disasters
{
    public class CreateDisasterDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTimeOffset? OccurredAtUtc { get; set; }
    }
}