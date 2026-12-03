
using EduTrack.ADONET.API.DTOs.Dashboard;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Services;
using Moq;
using Xunit;

namespace EduTrack.ADONET.Tests.Services
{
    public class DashboardServiceTests
    {
        private readonly Mock<IDashboardRepository>
            _repository;

        private readonly DashboardService _service;

        public DashboardServiceTests()
        {
            _repository = new Mock<IDashboardRepository>();

            _service = new DashboardService(
                _repository.Object);

            _repository
                .Setup(r => r.GetStatistics())
                .Returns(() => new DashboardDto
                {
                    TotalCourses = 4,
                    TotalResources = 4,
                    TotalCategories = 5,
                    TotalUsers = 2,
                    TotalStudents = 1,
                    TotalTeachers = 1
                });
        }

        [Fact]
        public void TeacherDashboard_ReturnsAllStatistics()
        {
            var result = _service.GetStatistics(true);

            Assert.Equal(4, result.TotalCourses);
            Assert.Equal(2, result.TotalUsers);
            Assert.Equal(1, result.TotalStudents);
            Assert.Equal(1, result.TotalTeachers);
        }

        [Fact]
        public void StudentDashboard_HidesUserStatistics()
        {
            var result = _service.GetStatistics(false);

            Assert.Equal(4, result.TotalCourses);
            Assert.Equal(4, result.TotalResources);

            Assert.Null(result.TotalUsers);
            Assert.Null(result.TotalStudents);
            Assert.Null(result.TotalTeachers);
        }
    }
}
