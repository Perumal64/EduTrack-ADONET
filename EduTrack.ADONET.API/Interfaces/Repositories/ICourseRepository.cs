
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Interfaces.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();

        Task<Course?> GetByIdAsync(int courseId);

        Task<int> CreateAsync(Course course);

        Task<bool> UpdateAsync(Course course);

        Task<bool> DeleteAsync(int courseId);
    }
}
