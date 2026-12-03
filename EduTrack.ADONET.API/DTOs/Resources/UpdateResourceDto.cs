
using System.ComponentModel.DataAnnotations;

namespace EduTrack.ADONET.API.DTOs.Resources
{
    public class UpdateResourceDto
    {
        [Range(1, int.MaxValue)]
        public int CourseId { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Title { get; set; }
            = string.Empty;

        [Required]
        [Url]
        [StringLength(2048)]
        public string ResourceUrl { get; set; }
            = string.Empty;
    }
}
