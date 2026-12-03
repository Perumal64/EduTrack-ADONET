
using EduTrack.ADONET.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly SqlConnectionFactory
            _connectionFactory;

        private readonly ILogger<HealthController> _logger;

        public HealthController(
            SqlConnectionFactory connectionFactory,
            ILogger<HealthController> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                Application = "EduTrack ADO.NET",
                Status = "Running",
                Message = "Backend API is working successfully."
            });
        }

        [HttpGet("database")]
        public async Task<IActionResult> CheckDatabase()
        {
            try
            {
                using SqlConnection connection =
                    _connectionFactory.CreateConnection();

                await connection.OpenAsync();

                using SqlCommand command =
                    new SqlCommand("SELECT 1", connection);

                await command.ExecuteScalarAsync();

                return Ok(new
                {
                    Status = "Success",
                    Message = "SQL Server connected successfully."
                });
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex,
                    "Database connectivity check failed.");

                return StatusCode(503, new
                {
                    Status = "Failed",
                    Message = "Database connection failed."
                });
            }
        }
    }
}
