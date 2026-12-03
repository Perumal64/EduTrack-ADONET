
using EduTrack.ADONET.API.DTOs.Resources;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Models;
using EduTrack.ADONET.API.Services;
using Moq;
using Xunit;

namespace EduTrack.ADONET.Tests.Services
{
    public class ResourceServiceTests
    {
        private readonly Mock<IResourceRepository> _repository;
        private readonly ResourceService _service;

        public ResourceServiceTests()
        {
            _repository = new Mock<IResourceRepository>();

            _service = new ResourceService(
                _repository.Object);
        }

        [Fact]
        public async Task Create_ValidResource_ReturnsId()
        {
            var dto = new CreateResourceDto
            {
                CourseId = 1,
                Title = "C# Documentation",
                ResourceUrl =
                    "https://learn.microsoft.com/"
            };

            _repository
                .Setup(r => r.CreateAsync(
                    It.IsAny<Resource>()))
                .ReturnsAsync(5);

            var result = await _service.CreateAsync(dto);

            Assert.Equal(5, result);
        }

        [Fact]
        public async Task Create_InvalidUrl_ThrowsException()
        {
            var dto = new CreateResourceDto
            {
                CourseId = 1,
                Title = "Invalid Resource",
                ResourceUrl = "invalid-url"
            };

            await Assert.ThrowsAsync<
                BusinessValidationException>(
                    () => _service.CreateAsync(dto));

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<Resource>()),
                Times.Never);
        }

        [Fact]
        public async Task GetAll_WithCourseId_ReturnsResources()
        {
            _repository
                .Setup(r => r.GetAllAsync(1))
                .ReturnsAsync(new List<Resource>
                {
                    new Resource
                    {
                        ResourceId = 1,
                        CourseId = 1,
                        Title = "C# Guide",
                        ResourceUrl = "https://example.com/"
                    },
                    new Resource
                    {
                        ResourceId = 2,
                        CourseId = 1,
                        Title = "LINQ Guide",
                        ResourceUrl = "https://example.com/"
                    }
                });

            var result = await _service.GetAllAsync(1);

            Assert.Equal(2, result.Count);

            Assert.All(result, resource =>
                Assert.Equal(1, resource.CourseId));

            _repository.Verify(
                r => r.GetAllAsync(1),
                Times.Once);
        }
    }
}
