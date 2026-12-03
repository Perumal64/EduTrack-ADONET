
using EduTrack.ADONET.API.DTOs.Dashboard;

namespace EduTrack.ADONET.API.Interfaces.Services
{
    public interface IDashboardService
    {
        DashboardDto GetStatistics(
            bool isTeacher);
    }
}
