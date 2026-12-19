using System.ComponentModel.DataAnnotations;

namespace ResQNet.BLL.DTOs.Authentication
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        [RegularExpression(@".*\S.*", ErrorMessage = "Display name cannot contain only whitespace.")]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }
    }
}