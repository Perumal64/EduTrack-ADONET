
using System.Data;
using EduTrack.ADONET.API.Data;
using EduTrack.ADONET.API.Models;
using EduTrack.ADONET.API.Interfaces.Repositories;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnectionFactory
            _connectionFactory;

        public UserRepository(
            SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // CREATE USER
        public async Task<int?> CreateAsync(User user)
        {
            string query = @"
                INSERT INTO dbo.Users
                (
                    Name,
                    DateOfBirth,
                    Designation,
                    Email,
                    PasswordHash
                )
                OUTPUT INSERTED.UserId
                VALUES
                (
                    @Name,
                    @DateOfBirth,
                    @Designation,
                    @Email,
                    @PasswordHash
                )";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Name", SqlDbType.NVarChar, 100)
                .Value = user.Name;

            command.Parameters.Add(
                "@DateOfBirth", SqlDbType.Date)
                .Value = user.DateOfBirth
                    .ToDateTime(TimeOnly.MinValue);

            command.Parameters.Add(
                "@Designation", SqlDbType.NVarChar, 20)
                .Value = user.Designation;

            command.Parameters.Add(
                "@Email", SqlDbType.NVarChar, 255)
                .Value = user.Email;

            command.Parameters.Add(
                "@PasswordHash", SqlDbType.NVarChar, 500)
                .Value = user.PasswordHash;

            await connection.OpenAsync();

            try
            {
                var result =
                    await command.ExecuteScalarAsync();

                return Convert.ToInt32(result);
            }
            catch (SqlException ex)
                when (ex.Number == 2601 ||
                      ex.Number == 2627)
            {
                // Duplicate unique value
                return null;
            }
        }

        // GET USER BY EMAIL
        public async Task<User?> GetByEmailAsync(
            string email)
        {
            string query = @"
                SELECT
                    UserId,
                    Name,
                    DateOfBirth,
                    Designation,
                    Email,
                    PasswordHash,
                    CreatedAt
                FROM dbo.Users
                WHERE Email = @Email";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Email", SqlDbType.NVarChar, 255)
                .Value = email;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapUser(reader);
            }

            return null;
        }

        // GET USER BY ID
        public async Task<User?> GetByIdAsync(
            int userId)
        {
            string query = @"
                SELECT
                    UserId,
                    Name,
                    DateOfBirth,
                    Designation,
                    Email,
                    PasswordHash,
                    CreatedAt
                FROM dbo.Users
                WHERE UserId = @UserId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@UserId", SqlDbType.Int)
                .Value = userId;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapUser(reader);
            }

            return null;
        }

        // MANUAL OBJECT MAPPING
        private static User MapUser(
            SqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(0),

                Name = reader.GetString(1),

                DateOfBirth = DateOnly.FromDateTime(
                    reader.GetDateTime(2)),

                Designation = reader.GetString(3),

                Email = reader.GetString(4),

                PasswordHash = reader.GetString(5),

                CreatedAt = reader.GetDateTime(6)
            };
        }
    }
}
