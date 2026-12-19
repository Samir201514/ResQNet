using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.DTOs.User
{
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
    }
}