
using System.ComponentModel.DataAnnotations;

namespace EduTrack.ADONET.API.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateOnly? DateOfBirth { get; set; }

        [Required]
        [RegularExpression(
            @"\A(Student|Teacher)\z",
            ErrorMessage = "Designation must be Student or Teacher.")]
        public string Designation { get; set; }
            = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(128, MinimumLength = 12)]
        public string Password { get; set; }
            = string.Empty;
    }
}
