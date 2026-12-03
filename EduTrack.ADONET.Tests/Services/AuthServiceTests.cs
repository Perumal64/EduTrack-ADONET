
using EduTrack.ADONET.API.DTOs.Auth;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;
using EduTrack.ADONET.API.Models;
using EduTrack.ADONET.API.Services;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;

namespace EduTrack.ADONET.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _repository;
        private readonly Mock<IJwtService> _jwtService;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _repository = new Mock<IUserRepository>();
            _jwtService = new Mock<IJwtService>();
            _passwordHasher = new PasswordHasher<User>();

            _service = new AuthService(
                _repository.Object,
                _jwtService.Object,
                _passwordHasher);
        }

        [Fact]
        public async Task Register_ValidUser_ReturnsProfile()
        {
            // Arrange
            var dto = new RegisterDto
            {
                Name = "Test Teacher",
                Email = "test@example.com",
                Password = "TestPassword@123",
                Designation = "Teacher",
                DateOfBirth = new DateOnly(1995, 5, 15)
            };

            _repository
                .Setup(r => r.GetByEmailAsync(dto.Email))
                .ReturnsAsync((User?)null);

            _repository
                .Setup(r => r.CreateAsync(It.IsAny<User>()))
                .ReturnsAsync((int?)1);

            // Act
            var result = await _service.RegisterAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.UserId);
            Assert.Equal(dto.Email, result.Email);

            _repository.Verify(
                r => r.CreateAsync(
                    It.Is<User>(u =>
                        u.PasswordHash != dto.Password &&
                        !string.IsNullOrEmpty(u.PasswordHash))),
                Times.Once);
        }

        [Fact]
        public async Task Register_DuplicateEmail_ReturnsNull()
        {
            var dto = new RegisterDto
            {
                Email = "test@example.com"
            };

            _repository
                .Setup(r => r.GetByEmailAsync(dto.Email))
                .ReturnsAsync(new User
                {
                    UserId = 1,
                    Email = dto.Email
                });

            var result = await _service.RegisterAsync(dto);

            Assert.Null(result);

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<User>()),
                Times.Never);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            var user = new User
            {
                UserId = 1,
                Name = "Test Teacher",
                Email = "test@example.com",
                Designation = "Teacher"
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user, "TestPassword@123");

            _repository
                .Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);

            _jwtService
                .Setup(j => j.GenerateToken(user))
                .Returns("mock-jwt-token");

            var result = await _service.LoginAsync(
                new LoginDto
                {
                    Email = user.Email,
                    Password = "TestPassword@123"
                });

            Assert.NotNull(result);
            Assert.Equal("mock-jwt-token", result.Token);
            Assert.Equal("Teacher", result.User.Designation);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            var user = new User
            {
                UserId = 1,
                Email = "test@example.com"
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user, "TestPassword@123");

            _repository
                .Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var result = await _service.LoginAsync(
                new LoginDto
                {
                    Email = user.Email,
                    Password = "WrongPassword"
                });

            Assert.Null(result);

            _jwtService.Verify(
                j => j.GenerateToken(It.IsAny<User>()),
                Times.Never);
        }

        [Fact]
        public async Task Login_UnknownEmail_ReturnsNull()
        {
            _repository
                .Setup(r => r.GetByEmailAsync(
                    "unknown@example.com"))
                .ReturnsAsync((User?)null);

            var result = await _service.LoginAsync(
                new LoginDto
                {
                    Email = "unknown@example.com",
                    Password = "TestPassword@123"
                });

            Assert.Null(result);
        }
    }
}
