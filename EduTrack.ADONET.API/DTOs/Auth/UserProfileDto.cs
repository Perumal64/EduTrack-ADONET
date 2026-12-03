
namespace EduTrack.ADONET.API.DTOs.Auth
{
    public class UserProfileDto
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public string Designation { get; set; }
            = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
