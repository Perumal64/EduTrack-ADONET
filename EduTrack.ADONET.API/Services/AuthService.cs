
using EduTrack.ADONET.API.DTOs.Auth;
using EduTrack.ADONET.API.Models;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace EduTrack.ADONET.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository
            _userRepository;

        private readonly IJwtService
            _jwtService;

        private readonly IPasswordHasher<User>
            _passwordHasher;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        // =====================================
        // USER REGISTRATION
        // =====================================

        public async Task<UserProfileDto?> RegisterAsync(
            RegisterDto dto)
        {
            string email =
                dto.Email.Trim().ToLowerInvariant();

            // Check whether email already exists
            var existingUser =
                await _userRepository
                    .GetByEmailAsync(email);

            if (existingUser != null)
            {
                return null;
            }

            // Create user object
            var user = new User
            {
                Name = dto.Name.Trim(),

                DateOfBirth = dto.DateOfBirth!.Value,

                Designation = dto.Designation,

                Email = email
            };

            // Generate password hash
            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    dto.Password);

            // Insert user into SQL Server
            var userId =
                await _userRepository.CreateAsync(user);

            if (!userId.HasValue)
            {
                return null;
            }

            user.UserId = userId.Value;

            return MapProfile(user);
        }

        // =====================================
        // USER LOGIN
        // =====================================

        public async Task<AuthResponseDto?> LoginAsync(
            LoginDto dto)
        {
            string email =
                dto.Email.Trim().ToLowerInvariant();

            // Find registered user
            var user =
                await _userRepository
                    .GetByEmailAsync(email);

            if (user == null)
            {
                return null;
            }

            // Verify password
            var result =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.Password);

            if (result ==
                PasswordVerificationResult.Failed)
            {
                return null;
            }

            // Generate JWT token
            string token =
                _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                User = MapProfile(user)
            };
        }

        // =====================================
        // GET USER PROFILE
        // =====================================

        public async Task<UserProfileDto?>
            GetProfileAsync(int userId)
        {
            var user =
                await _userRepository
                    .GetByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            return MapProfile(user);
        }

        // =====================================
        // MODEL TO DTO MAPPING
        // =====================================

        private static UserProfileDto MapProfile(
            User user)
        {
            return new UserProfileDto
            {
                UserId = user.UserId,

                Name = user.Name,

                DateOfBirth = user.DateOfBirth,

                Designation = user.Designation,

                Email = user.Email
            };
        }
    }
}
