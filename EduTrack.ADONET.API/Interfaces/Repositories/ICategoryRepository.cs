
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
    }
}
