
using EduTrack.ADONET.API.Constants;
using EduTrack.ADONET.API.DTOs.Dashboard;
using EduTrack.ADONET.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.ADONET.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(
        Roles = Roles.Student + "," + Roles.Teacher)]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService
            _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public ActionResult<DashboardDto>
            GetStatistics()
        {
            bool isTeacher =
                User.IsInRole(Roles.Teacher);

            var dashboard =
                _dashboardService.GetStatistics(
                    isTeacher);

            return Ok(dashboard);
        }
    }
}
