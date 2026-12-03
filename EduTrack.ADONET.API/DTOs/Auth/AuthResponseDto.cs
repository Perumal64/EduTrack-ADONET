
namespace EduTrack.ADONET.API.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public UserProfileDto User { get; set; }
            = new UserProfileDto();
    }
}
