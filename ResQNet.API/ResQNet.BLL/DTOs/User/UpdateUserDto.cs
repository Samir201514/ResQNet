using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ResQNet.BLL.DTOs.User
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }
    }
}