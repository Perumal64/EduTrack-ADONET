
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Interfaces.Repositories
{
    public interface IResourceRepository
    {
        Task<List<Resource>> GetAllAsync(
            int? courseId = null);

        Task<Resource?> GetByIdAsync(
            int resourceId);

        Task<int> CreateAsync(Resource resource);

        Task<bool> UpdateAsync(Resource resource);

        Task<bool> DeleteAsync(int resourceId);
    }
}
