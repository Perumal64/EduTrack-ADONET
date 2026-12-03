
using System.Data;
using EduTrack.ADONET.API.Data;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Models;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly SqlConnectionFactory
            _connectionFactory;

        public CourseRepository(
            SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Common SELECT query with SQL joins
        private const string SelectQuery = @"
            SELECT
                c.CourseId,
                c.CourseName,
                c.Description,
                c.CategoryId,
                cat.CategoryName,
                c.CreatedBy,
                u.Name AS TeacherName,
                c.CreatedAt,
                c.UpdatedAt
            FROM dbo.Courses c
            INNER JOIN dbo.Categories cat
                ON c.CategoryId = cat.CategoryId
            INNER JOIN dbo.Users u
                ON c.CreatedBy = u.UserId";

        // =====================================
        // READ - GET ALL COURSES
        // =====================================

        public async Task<List<Course>> GetAllAsync()
        {
            List<Course> courses = new List<Course>();

            string query = SelectQuery +
                " ORDER BY c.CourseId DESC";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                courses.Add(MapCourse(reader));
            }

            return courses;
        }

        // =====================================
        // READ - GET COURSE BY ID
        // =====================================

        public async Task<Course?> GetByIdAsync(
            int courseId)
        {
            string query = SelectQuery +
                " WHERE c.CourseId = @CourseId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@CourseId", SqlDbType.Int)
                .Value = courseId;

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapCourse(reader);
            }

            return null;
        }

        // =====================================
        // CREATE COURSE
        // =====================================

        public async Task<int> CreateAsync(
            Course course)
        {
            string query = @"
                INSERT INTO dbo.Courses
                (
                    CourseName,
                    Description,
                    CategoryId,
                    CreatedBy
                )
                OUTPUT INSERTED.CourseId
                VALUES
                (
                    @CourseName,
                    @Description,
                    @CategoryId,
                    @CreatedBy
                )";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            AddCourseParameters(command, course);

            command.Parameters.Add(
                "@CreatedBy", SqlDbType.Int)
                .Value = course.CreatedBy;

            await connection.OpenAsync();

            try
            {
                var result =
                    await command.ExecuteScalarAsync();

                if (result is int courseId)
                {
                    return courseId;
                }

                throw new InvalidOperationException(
                    "Course ID was not returned.");
            }
            catch (SqlException ex)
                when (ex.Number == 547)
            {
                throw new BusinessValidationException(
                    "The selected category or user does not exist.",
                    ex);
            }
        }

        // =====================================
        // UPDATE COURSE
        // =====================================

        public async Task<bool> UpdateAsync(
            Course course)
        {
            string query = @"
                UPDATE dbo.Courses
                SET
                    CourseName = @CourseName,
                    Description = @Description,
                    CategoryId = @CategoryId,
                    UpdatedAt = SYSUTCDATETIME()
                WHERE CourseId = @CourseId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            AddCourseParameters(command, course);

            command.Parameters.Add(
                "@CourseId", SqlDbType.Int)
                .Value = course.CourseId;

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
                    "The selected category does not exist.",
                    ex);
            }
        }

        // =====================================
        // DELETE COURSE
        // =====================================

        public async Task<bool> DeleteAsync(
            int courseId)
        {
            string query = @"
                DELETE FROM dbo.Courses
                WHERE CourseId = @CourseId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@CourseId", SqlDbType.Int)
                .Value = courseId;

            await connection.OpenAsync();

            int rowsAffected =
                await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // =====================================
        // COMMON SQL PARAMETERS
        // =====================================

        private static void AddCourseParameters(
            SqlCommand command,
            Course course)
        {
            command.Parameters.Add(
                "@CourseName", SqlDbType.NVarChar, 150)
                .Value = course.CourseName;

            command.Parameters.Add(
                "@Description", SqlDbType.NVarChar, 1000)
                .Value = course.Description;

            command.Parameters.Add(
                "@CategoryId", SqlDbType.Int)
                .Value = course.CategoryId;
        }

        // =====================================
        // MANUAL SQL TO C# OBJECT MAPPING
        // =====================================

        private static Course MapCourse(
            SqlDataReader reader)
        {
            return new Course
            {
                CourseId = reader.GetInt32(0),

                CourseName = reader.GetString(1),

                Description = reader.GetString(2),

                CategoryId = reader.GetInt32(3),

                CategoryName = reader.GetString(4),

                CreatedBy = reader.GetInt32(5),

                TeacherName = reader.GetString(6),

                CreatedAt = DateTime.SpecifyKind(
                    reader.GetDateTime(7),
                    DateTimeKind.Utc),

                UpdatedAt = reader.IsDBNull(8)
                    ? null
                    : DateTime.SpecifyKind(
                        reader.GetDateTime(8),
                        DateTimeKind.Utc)
            };
        }
    }
}
