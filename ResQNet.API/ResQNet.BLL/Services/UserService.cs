using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserProfileRepository _profileRepository;

        public UserService(IUserProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }

        public async Task<UserProfile> GetProfileAsync(string userId)
        {
            var profile = await _profileRepository.GetByUserIdAsync(userId);

            if (profile == null)
                throw new KeyNotFoundException("User profile not found.");

            return profile;
        }
        public async Task<UserProfile> UpdateProfileAsync(
            string userId,
            string displayName,
            string? phoneNumber)
        {
            var profile = await GetProfileAsync(userId);

            profile.DisplayName = displayName;
            profile.PhoneNumber = phoneNumber;
            profile.UpdatedAtUtc = DateTimeOffset.UtcNow;

            return await _profileRepository.UpdateAsync(profile);
        }
    }
}