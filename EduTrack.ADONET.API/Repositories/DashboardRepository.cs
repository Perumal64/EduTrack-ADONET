
using System.Data;
using EduTrack.ADONET.API.Data;
using EduTrack.ADONET.API.DTOs.Dashboard;
using EduTrack.ADONET.API.Interfaces.Repositories;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Repositories
{
    public class DashboardRepository
        : IDashboardRepository
    {
        private readonly SqlConnectionFactory
            _connectionFactory;

        public DashboardRepository(
            SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public DashboardDto GetStatistics()
        {
            // 1. SQL queries for multiple result sets

            string query = @"
                SELECT
                    (SELECT COUNT(*)
                     FROM dbo.Courses) AS TotalCourses,

                    (SELECT COUNT(*)
                     FROM dbo.Resources) AS TotalResources,

                    (SELECT COUNT(*)
                     FROM dbo.Categories) AS TotalCategories,

                    (SELECT COUNT(*)
                     FROM dbo.Users) AS TotalUsers,

                    (SELECT COUNT(*)
                     FROM dbo.Users
                     WHERE Designation = 'Student')
                        AS TotalStudents,

                    (SELECT COUNT(*)
                     FROM dbo.Users
                     WHERE Designation = 'Teacher')
                        AS TotalTeachers;

                SELECT
                    cat.CategoryId,
                    cat.CategoryName,
                    COUNT(c.CourseId) AS CourseCount
                FROM dbo.Categories cat
                LEFT JOIN dbo.Courses c
                    ON cat.CategoryId = c.CategoryId
                GROUP BY
                    cat.CategoryId,
                    cat.CategoryName
                ORDER BY cat.CategoryId;";

            // 2. Create an in-memory DataSet

            using DataSet dataSet = new DataSet();

            // 3. Retrieve data using SqlDataAdapter

            using (SqlConnection connection =
                _connectionFactory.CreateConnection())
            {
                using SqlCommand command =
                    new SqlCommand(query, connection);

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                adapter.Fill(dataSet);
            }

            // The connection is disposed here.
            // The data remains available in the DataSet.

            // 4. Name the DataTables

            dataSet.Tables[0].TableName =
                "Summary";

            dataSet.Tables[1].TableName =
                "CoursesByCategory";

            // 5. Read dashboard summary

            DataRow summary =
                dataSet.Tables["Summary"]!.Rows[0];

            DashboardDto dashboard = new DashboardDto
            {
                TotalCourses =
                    Convert.ToInt32(
                        summary["TotalCourses"]),

                TotalResources =
                    Convert.ToInt32(
                        summary["TotalResources"]),

                TotalCategories =
                    Convert.ToInt32(
                        summary["TotalCategories"]),

                TotalUsers =
                    Convert.ToInt32(
                        summary["TotalUsers"]),

                TotalStudents =
                    Convert.ToInt32(
                        summary["TotalStudents"]),

                TotalTeachers =
                    Convert.ToInt32(
                        summary["TotalTeachers"])
            };

            // 6. Read category-wise course counts

            DataTable categoryTable =
                dataSet.Tables["CoursesByCategory"]!;

            foreach (DataRow row in categoryTable.Rows)
            {
                dashboard.CoursesByCategory.Add(
                    new CategoryCourseCountDto
                    {
                        CategoryId =
                            Convert.ToInt32(
                                row["CategoryId"]),

                        CategoryName =
                            Convert.ToString(
                                row["CategoryName"])
                            ?? string.Empty,

                        CourseCount =
                            Convert.ToInt32(
                                row["CourseCount"])
                    });
            }

            // 7. Return the dashboard statistics

            return dashboard;
        }
    }
}
