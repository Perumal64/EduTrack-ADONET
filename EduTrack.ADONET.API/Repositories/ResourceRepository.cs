
using System.Data;
using EduTrack.ADONET.API.Data;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Models;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Repositories
{
    public class ResourceRepository
        : IResourceRepository
    {
        private readonly SqlConnectionFactory
            _connectionFactory;

        public ResourceRepository(
            SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Common SELECT query
        private const string SelectQuery = @"
            SELECT
                r.ResourceId,
                r.CourseId,
                c.CourseName,
                r.Title,
                r.ResourceUrl,
                r.CreatedAt
            FROM dbo.Resources r
            INNER JOIN dbo.Courses c
                ON r.CourseId = c.CourseId";

        // =====================================
        // GET ALL RESOURCES / FILTER BY COURSE
        // =====================================

        public async Task<List<Resource>> GetAllAsync(
            int? courseId = null)
        {
            List<Resource> resources =
                new List<Resource>();

            string query = SelectQuery;

            if (courseId.HasValue)
            {
                query +=
                    " WHERE r.CourseId = @CourseId";
            }

            query += " ORDER BY r.ResourceId DESC";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            if (courseId.HasValue)
            {
                command.Parameters.Add(
                    "@CourseId", SqlDbType.Int)
                    .Value = courseId.Value;
            }

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                resources.Add(MapResource(reader));
            }

            return resources;
        }

        // =====================================
        // GET RESOURCE BY ID
        // =====================================

        public async Task<Resource?> GetByIdAsync(
            int resourceId)
        {
            string query = SelectQuery +
                " WHERE r.ResourceId = @ResourceId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@ResourceId", SqlDbType.Int)
                .Value = resourceId;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapResource(reader);
            }

            return null;
        }

        // =====================================
        // CREATE RESOURCE
        // =====================================

        public async Task<int> CreateAsync(
            Resource resource)
        {
            string query = @"
                INSERT INTO dbo.Resources
                (
                    CourseId,
                    Title,
                    ResourceUrl
                )
                OUTPUT INSERTED.ResourceId
                VALUES
                (
                    @CourseId,
                    @Title,
                    @ResourceUrl
                )";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            AddResourceParameters(command, resource);

            await connection.OpenAsync();

            try
            {
                var result =
                    await command.ExecuteScalarAsync();

                if (result is int resourceId)
                {
                    return resourceId;
                }

                throw new InvalidOperationException(
                    "Resource ID was not returned.");
            }
            catch (SqlException ex)
                when (ex.Number == 547)
            {
                throw new BusinessValidationException(
                    "The selected course does not exist.",
                    ex);
            }
        }

        // =====================================
        // UPDATE RESOURCE
        // =====================================

        public async Task<bool> UpdateAsync(
            Resource resource)
        {
            string query = @"
                UPDATE dbo.Resources
                SET
                    CourseId = @CourseId,
                    Title = @Title,
                    ResourceUrl = @ResourceUrl
                WHERE ResourceId = @ResourceId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            AddResourceParameters(command, resource);

            command.Parameters.Add(
                "@ResourceId", SqlDbType.Int)
                .Value = resource.ResourceId;

            await connection.OpenAsync();

            try
            {
                int rowsAffected =
                    await command.ExecuteNonQueryAsync();

                return rowsAffected > 0;
            }
            catch (SqlException ex)
                when (ex.Number == 547)
            {
                throw new BusinessValidationException(
                    "The selected course does not exist.",
                    ex);
            }
        }

        // =====================================
        // DELETE RESOURCE
        // =====================================

        public async Task<bool> DeleteAsync(
            int resourceId)
        {
            string query = @"
                DELETE FROM dbo.Resources
                WHERE ResourceId = @ResourceId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@ResourceId", SqlDbType.Int)
                .Value = resourceId;

            await connection.OpenAsync();

            int rowsAffected =
                await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // =====================================
        // COMMON SQL PARAMETERS
        // =====================================

        private static void AddResourceParameters(
            SqlCommand command,
            Resource resource)
        {
            command.Parameters.Add(
                "@CourseId", SqlDbType.Int)
                .Value = resource.CourseId;

            command.Parameters.Add(
                "@Title", SqlDbType.NVarChar, 200)
                .Value = resource.Title;

            command.Parameters.Add(
                "@ResourceUrl", SqlDbType.NVarChar, 2048)
                .Value = resource.ResourceUrl;
        }

        // =====================================
        // MANUAL OBJECT MAPPING
        // =====================================

        private static Resource MapResource(
            SqlDataReader reader)
        {
            return new Resource
            {
                ResourceId = reader.GetInt32(0),

                CourseId = reader.GetInt32(1),

                CourseName = reader.GetString(2),

                Title = reader.GetString(3),

                ResourceUrl = reader.GetString(4),

                CreatedAt = DateTime.SpecifyKind(
                    reader.GetDateTime(5),
                    DateTimeKind.Utc)
            };
        }
    }
}
