
using EduTrack.ADONET.API.DTOs.Dashboard;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;

namespace EduTrack.ADONET.API.Services
{
    public class DashboardService
        : IDashboardService
    {
        private readonly IDashboardRepository
            _dashboardRepository;

        public DashboardService(
            IDashboardRepository dashboardRepository)
        {
            _dashboardRepository =
                dashboardRepository;
        }

        public DashboardDto GetStatistics(
            bool isTeacher)
        {
            DashboardDto dashboard =
                _dashboardRepository.GetStatistics();

            // Hide user statistics from Students

            if (!isTeacher)
            {
                dashboard.TotalUsers = null;

                dashboard.TotalStudents = null;

                dashboard.TotalTeachers = null;
            }

            return dashboard;
        }
    }
}
