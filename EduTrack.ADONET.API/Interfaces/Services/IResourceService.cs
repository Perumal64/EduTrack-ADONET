
using EduTrack.ADONET.API.DTOs.Resources;

namespace EduTrack.ADONET.API.Interfaces.Services
{
    public interface IResourceService
    {
        Task<List<ResourceResponseDto>> GetAllAsync(
            int? courseId = null);

        Task<ResourceResponseDto?> GetByIdAsync(
            int resourceId);

        Task<int> CreateAsync(CreateResourceDto dto);

        Task<bool> UpdateAsync(
            int resourceId,
            UpdateResourceDto dto);

        Task<bool> DeleteAsync(int resourceId);
    }
}
