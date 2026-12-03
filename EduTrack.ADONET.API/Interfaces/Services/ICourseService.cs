
using EduTrack.ADONET.API.DTOs.Courses;

namespace EduTrack.ADONET.API.Interfaces.Services
{
    public interface ICourseService
    {
        Task<List<CourseResponseDto>> GetAllAsync();

        Task<CourseResponseDto?> GetByIdAsync(
            int courseId);

        Task<int> CreateAsync(
            CreateCourseDto dto,
            int teacherId);

        Task<bool> UpdateAsync(
            int courseId,
            UpdateCourseDto dto);

        Task<bool> DeleteAsync(int courseId);
    }
}
