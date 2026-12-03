
using EduTrack.ADONET.API.DTOs.Categories;

namespace EduTrack.ADONET.API.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();
    }
}
