
namespace EduTrack.ADONET.API.DTOs.Dashboard
{
    public class DashboardDto
    {
        public int TotalCourses { get; set; }

        public int TotalResources { get; set; }

        public int TotalCategories { get; set; }

        public int? TotalUsers { get; set; }

        public int? TotalStudents { get; set; }

        public int? TotalTeachers { get; set; }

        public List<CategoryCourseCountDto>
            CoursesByCategory
        { get; set; } = new();
    }

    public class CategoryCourseCountDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
            = string.Empty;

        public int CourseCount { get; set; }
    }
}
