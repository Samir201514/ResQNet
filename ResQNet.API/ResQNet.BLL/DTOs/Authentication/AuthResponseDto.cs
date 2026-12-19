using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.DTOs.Authentication
{
    public class AuthResponseDto
    {
        public string UserId { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }
    }
}