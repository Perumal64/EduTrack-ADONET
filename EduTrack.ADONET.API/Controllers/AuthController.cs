
using System.IdentityModel.Tokens.Jwt;
using EduTrack.ADONET.API.Constants;
using EduTrack.ADONET.API.DTOs.Auth;
using EduTrack.ADONET.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.ADONET.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(
            IAuthService authService)
        {
            _authService = authService;
        }

        // =====================================
        // REGISTER USER
        // POST: api/auth/register
        // =====================================

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto dto)
        {
            if (dto.DateOfBirth == null ||
                dto.DateOfBirth.Value >=
                    DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new
                {
                    message =
                        "Date of birth must be in the past."
                });
            }

            if (dto.Name.Trim().Length < 2)
            {
                return BadRequest(new
                {
                    message = "Enter a valid name."
                });
            }

            var user =
                await _authService.RegisterAsync(dto);

            if (user == null)
            {
                return Conflict(new
                {
                    message =
                        "Email is already registered."
                });
            }

            return StatusCode(201, new
            {
                message =
                    "Account registered successfully.",

                user = user
            });
        }

        // =====================================
        // LOGIN USER
        // POST: api/auth/login
        // =====================================

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto)
        {
            var result =
                await _authService.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message =
                        "Invalid email or password."
                });
            }

            return Ok(result);
        }

        // =====================================
        // GET AUTHENTICATED USER PROFILE
        // GET: api/auth/me
        // =====================================

        [Authorize(
            Roles = Roles.Student + "," + Roles.Teacher)]
        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            string? userIdClaim = User.FindFirst(
                JwtRegisteredClaimNames.Sub)?.Value;

            if (!int.TryParse(
                userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var user =
                await _authService.GetProfileAsync(userId);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return Ok(user);
        }

        // =====================================
        // TEMPORARY TEACHER AUTHORIZATION TEST
        // GET: api/auth/teacher-check
        // =====================================

        [Authorize(Roles = Roles.Teacher)]
        [HttpGet("teacher-check")]
        public IActionResult TeacherCheck()
        {
            return Ok(new
            {
                message =
                    "Teacher authorization successful.",

                role = "Teacher"
            });
        }
    }
}
