
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<int?> CreateAsync(User user);

        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(int userId);
    }
}
