using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Contracts
{
    public class AuthResult
    {
        public ApplicationUser User { get; set; } = null!;

        public string Token { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }
    }
}