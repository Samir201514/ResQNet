using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Interfaces
{
    public interface IUserService
    {
        Task<UserProfile> GetProfileAsync(string userId);

        Task<UserProfile> UpdateProfileAsync(
            string userId,
            string displayName,
            string? phoneNumber);
    }
}