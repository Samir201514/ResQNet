using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Interfaces
{
    public interface IUserProfileRepository
    {
        Task<UserProfile?> GetByUserIdAsync(string userId);

        Task<UserProfile> CreateAsync(UserProfile profile);

        Task<UserProfile> UpdateAsync(UserProfile profile);
    }
}