
using EduTrack.ADONET.API.DTOs.Dashboard;

namespace EduTrack.ADONET.API.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        DashboardDto GetStatistics();
    }
}
