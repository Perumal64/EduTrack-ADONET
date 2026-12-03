
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
