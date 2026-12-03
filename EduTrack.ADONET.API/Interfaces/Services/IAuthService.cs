
using EduTrack.ADONET.API.DTOs.Auth;

namespace EduTrack.ADONET.API.Interfaces.Services
{
    public interface IAuthService
    {
        Task<UserProfileDto?> RegisterAsync(
            RegisterDto dto);

        Task<AuthResponseDto?> LoginAsync(
            LoginDto dto);

        Task<UserProfileDto?> GetProfileAsync(
            int userId);
    }
}
