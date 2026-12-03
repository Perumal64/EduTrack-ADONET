
using EduTrack.ADONET.API.Data;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Models;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Repositories
{
    public class CategoryRepository
        : ICategoryRepository
    {
        private readonly SqlConnectionFactory
            _connectionFactory;

        public CategoryRepository(
            SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            List<Category> categories =
                new List<Category>();

            string query = @"
                SELECT
                    CategoryId,
                    CategoryName,
                    Description
                FROM dbo.Categories
                ORDER BY CategoryId";

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                Category category = new Category
                {
                    CategoryId = reader.GetInt32(0),

                    CategoryName = reader.GetString(1),

                    Description = reader.IsDBNull(2)
                        ? null
                        : reader.GetString(2)
                };

                categories.Add(category);
            }

            return categories;
        }
    }
}
