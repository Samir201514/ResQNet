using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ResQNet.BLL.Contracts;
using ResQNet.BLL.Interfaces;
using ResQNet.BLL.Options;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Text;

namespace ResQNet.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserProfileRepository _profileRepository;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IUserProfileRepository profileRepository,
            IOptions<JwtSettings> jwtOptions)
        {
            _userManager = userManager;
            _profileRepository = profileRepository;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<AuthResult> RegisterAsync(
            string displayName,
            string email,
            string password,
            string? phoneNumber)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
                throw new InvalidOperationException("Email is already registered.");

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                PhoneNumber = phoneNumber
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            try
            {
                var profile = new UserProfile
                {
                    UserId = user.Id,
                    DisplayName = displayName,
                    PhoneNumber = phoneNumber,
                    CreatedAtUtc = DateTimeOffset.UtcNow,
                    UpdatedAtUtc = DateTimeOffset.UtcNow
                };

                await _profileRepository.CreateAsync(profile);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                throw;
            }

            return GenerateToken(user);
        }

        public async Task<AuthResult> LoginAsync(
            string email,
            string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, password))
            {
                throw new AuthenticationException("Invalid email or password.");
            }

            if (await _userManager.IsLockedOutAsync(user))
                throw new UnauthorizedAccessException("Account is temporarily locked.");

            return GenerateToken(user);
        }

        private AuthResult GenerateToken(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return new AuthResult
            {
                User = user,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expiresAt
            };
        }
    }
}