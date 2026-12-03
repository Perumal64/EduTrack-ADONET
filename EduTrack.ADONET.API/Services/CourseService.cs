
using EduTrack.ADONET.API.DTOs.Courses;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository
            _courseRepository;

        public CourseService(
            ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        // =====================================
        // GET ALL COURSES
        // =====================================

        public async Task<List<CourseResponseDto>>
            GetAllAsync()
        {
            var courses =
                await _courseRepository.GetAllAsync();

            return courses
                .Select(MapCourseResponse)
                .ToList();
        }

        // =====================================
        // GET COURSE BY ID
        // =====================================

        public async Task<CourseResponseDto?>
            GetByIdAsync(int courseId)
        {
            var course =
                await _courseRepository
                    .GetByIdAsync(courseId);

            if (course == null)
            {
                return null;
            }

            return MapCourseResponse(course);
        }

        // =====================================
        // CREATE COURSE
        // =====================================

        public async Task<int> CreateAsync(
            CreateCourseDto dto,
            int teacherId)
        {
            ValidateCourse(
                dto.CourseName,
                dto.Description,
                dto.CategoryId);

            var course = new Course
            {
                CourseName = dto.CourseName.Trim(),

                Description = dto.Description.Trim(),

                CategoryId = dto.CategoryId,

                CreatedBy = teacherId
            };

            return await _courseRepository
                .CreateAsync(course);
        }

        // =====================================
        // UPDATE COURSE
        // =====================================

        public async Task<bool> UpdateAsync(
            int courseId,
            UpdateCourseDto dto)
        {
            ValidateCourse(
                dto.CourseName,
                dto.Description,
                dto.CategoryId);

            var course = new Course
            {
                CourseId = courseId,

                CourseName = dto.CourseName.Trim(),

                Description = dto.Description.Trim(),

                CategoryId = dto.CategoryId
            };

            return await _courseRepository
                .UpdateAsync(course);
        }

        // =====================================
        // DELETE COURSE
        // =====================================

        public async Task<bool> DeleteAsync(
            int courseId)
        {
            return await _courseRepository
                .DeleteAsync(courseId);
        }

        // =====================================
        // BUSINESS VALIDATION
        // =====================================

        private static void ValidateCourse(
            string courseName,
            string description,
            int categoryId)
        {
            if (string.IsNullOrWhiteSpace(courseName)
                || courseName.Trim().Length < 2
                || courseName.Length > 150)
            {
                throw new BusinessValidationException(
                    "Course name must contain 2 to 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(description)
                || description.Length > 1000)
            {
                throw new BusinessValidationException(
                    "Enter a valid course description.");
            }

            if (categoryId <= 0)
            {
                throw new BusinessValidationException(
                    "Select a valid category.");
            }
        }

        // =====================================
        // MODEL TO DTO MAPPING
        // =====================================

        private static CourseResponseDto
            MapCourseResponse(Course course)
        {
            return new CourseResponseDto
            {
                CourseId = course.CourseId,

                CourseName = course.CourseName,

                Description = course.Description,

                CategoryId = course.CategoryId,

                CategoryName = course.CategoryName,

                CreatedBy = course.CreatedBy,

                TeacherName = course.TeacherName,

                CreatedAt = course.CreatedAt,

                UpdatedAt = course.UpdatedAt
            };
        }
    }
}
