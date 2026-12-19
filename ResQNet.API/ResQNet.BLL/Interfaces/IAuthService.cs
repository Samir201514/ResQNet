using ResQNet.BLL.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(
            string displayName,
            string email,
            string password,
            string? phoneNumber);

        Task<AuthResult> LoginAsync(
            string email,
            string password);
    }
}