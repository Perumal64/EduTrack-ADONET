
using System.IdentityModel.Tokens.Jwt;
using EduTrack.ADONET.API.Constants;
using EduTrack.ADONET.API.DTOs.Courses;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.ADONET.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(
        Roles = Roles.Student + "," + Roles.Teacher)]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(
            ICourseService courseService)
        {
            _courseService = courseService;
        }

        // =====================================
        // GET ALL COURSES
        // GET: api/courses
        // Student and Teacher
        // =====================================

        [HttpGet]
        public async Task<
            ActionResult<List<CourseResponseDto>>>
            GetAll()
        {
            var courses =
                await _courseService.GetAllAsync();

            return Ok(courses);
        }

        // =====================================
        // GET COURSE BY ID
        // GET: api/courses/1
        // Student and Teacher
        // =====================================

        [HttpGet("{id:int:min(1)}")]
        public async Task<
            ActionResult<CourseResponseDto>>
            GetById(int id)
        {
            var course =
                await _courseService.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound(new
                {
                    message = "Course not found."
                });
            }

            return Ok(course);
        }

        // =====================================
        // CREATE COURSE
        // POST: api/courses
        // Teacher only
        // =====================================

        [HttpPost]
        [Authorize(Roles = Roles.Teacher)]
        public async Task<IActionResult> Create(
            CreateCourseDto dto)
        {
            string? userIdClaim = User.FindFirst(
                JwtRegisteredClaimNames.Sub)?.Value;

            if (!int.TryParse(
                    userIdClaim, out int teacherId)
                || teacherId <= 0)
            {
                return Unauthorized();
            }

            try
            {
                int courseId =
                    await _courseService
                        .CreateAsync(dto, teacherId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = courseId },
                    new
                    {
                        message =
                            "Course created successfully.",

                        courseId = courseId
                    });
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // =====================================
        // UPDATE COURSE
        // PUT: api/courses/1
        // Teacher only
        // =====================================

        [HttpPut("{id:int:min(1)}")]
        [Authorize(Roles = Roles.Teacher)]
        public async Task<IActionResult> Update(
            int id,
            UpdateCourseDto dto)
        {
            try
            {
                bool updated =
                    await _courseService
                        .UpdateAsync(id, dto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Course not found."
                    });
                }

                return NoContent();
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // =====================================
        // DELETE COURSE
        // DELETE: api/courses/1
        // Teacher only
        // =====================================

        [HttpDelete("{id:int:min(1)}")]
        [Authorize(Roles = Roles.Teacher)]
        public async Task<IActionResult> Delete(
            int id)
        {
            bool deleted =
                await _courseService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Course not found."
                });
            }

            return NoContent();
        }
    }
}
