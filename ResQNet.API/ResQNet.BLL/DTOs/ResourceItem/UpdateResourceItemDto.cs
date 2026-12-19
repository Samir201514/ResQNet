using System.ComponentModel.DataAnnotations;

namespace ResQNet.BLL.DTOs.ResourceItem
{
    public class UpdateResourceItemDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;
    }
}