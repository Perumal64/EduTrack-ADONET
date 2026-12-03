
using EduTrack.ADONET.API.DTOs.Courses;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Models;
using EduTrack.ADONET.API.Services;
using Moq;
using Xunit;

namespace EduTrack.ADONET.Tests.Services
{
    public class CourseServiceTests
    {
        private readonly Mock<ICourseRepository> _repository;
        private readonly CourseService _service;

        public CourseServiceTests()
        {
            _repository = new Mock<ICourseRepository>();

            _service = new CourseService(
                _repository.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsCourseList()
        {
            _repository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Course>
                {
                    new Course
                    {
                        CourseId = 1,
                        CourseName = "C# Programming",
                        CategoryId = 1,
                        CategoryName = "Programming"
                    }
                });

            var result = await _service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal(
                "C# Programming",
                result[0].CourseName);
        }

        [Fact]
        public async Task GetById_InvalidId_ReturnsNull()
        {
            _repository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Course?)null);

            var result = await _service.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task Create_ValidCourse_ReturnsId()
        {
            var dto = new CreateCourseDto
            {
                CourseName = "ASP.NET Core",
                Description = "Learn Web API development",
                CategoryId = 1
            };

            _repository
                .Setup(r => r.CreateAsync(It.IsAny<Course>()))
                .ReturnsAsync(10);

            var result = await _service.CreateAsync(dto, 1);

            Assert.Equal(10, result);

            _repository.Verify(
                r => r.CreateAsync(
                    It.Is<Course>(c =>
                        c.CourseName == dto.CourseName &&
                        c.CreatedBy == 1)),
                Times.Once);
        }

        [Fact]
        public async Task Create_EmptyName_ThrowsException()
        {
            var dto = new CreateCourseDto
            {
                CourseName = "",
                Description = "Test course",
                CategoryId = 1
            };

            await Assert.ThrowsAsync<
                BusinessValidationException>(
                    () => _service.CreateAsync(dto, 1));

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<Course>()),
                Times.Never);
        }

        [Fact]
        public async Task Update_ValidCourse_ReturnsTrue()
        {
            var dto = new UpdateCourseDto
            {
                CourseName = "Advanced C#",
                Description = "Advanced C# concepts",
                CategoryId = 1
            };

            _repository
                .Setup(r => r.UpdateAsync(It.IsAny<Course>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateAsync(1, dto);

            Assert.True(result);

            _repository.Verify(
                r => r.UpdateAsync(
                    It.Is<Course>(c =>
                        c.CourseId == 1 &&
                        c.CourseName == dto.CourseName)),
                Times.Once);
        }

        [Fact]
        public async Task Delete_ExistingCourse_ReturnsTrue()
        {
            _repository
                .Setup(r => r.DeleteAsync(1))
                .ReturnsAsync(true);

            var result = await _service.DeleteAsync(1);

            Assert.True(result);

            _repository.Verify(
                r => r.DeleteAsync(1),
                Times.Once);
        }
    }
}
