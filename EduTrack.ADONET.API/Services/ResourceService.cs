
using EduTrack.ADONET.API.DTOs.Resources;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;
using EduTrack.ADONET.API.Models;

namespace EduTrack.ADONET.API.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceRepository
            _resourceRepository;

        public ResourceService(
            IResourceRepository resourceRepository)
        {
            _resourceRepository = resourceRepository;
        }

        // =====================================
        // GET ALL / FILTERED RESOURCES
        // =====================================

        public async Task<List<ResourceResponseDto>>
            GetAllAsync(int? courseId = null)
        {
            var resources =
                await _resourceRepository
                    .GetAllAsync(courseId);

            return resources
                .Select(MapResourceResponse)
                .ToList();
        }

        // =====================================
        // GET RESOURCE BY ID
        // =====================================

        public async Task<ResourceResponseDto?>
            GetByIdAsync(int resourceId)
        {
            var resource =
                await _resourceRepository
                    .GetByIdAsync(resourceId);

            if (resource == null)
            {
                return null;
            }

            return MapResourceResponse(resource);
        }

        // =====================================
        // CREATE RESOURCE
        // =====================================

        public async Task<int> CreateAsync(
            CreateResourceDto dto)
        {
            ValidateResource(
                dto.CourseId,
                dto.Title,
                dto.ResourceUrl);

            var resource = new Resource
            {
                CourseId = dto.CourseId,

                Title = dto.Title.Trim(),

                ResourceUrl = dto.ResourceUrl.Trim()
            };

            return await _resourceRepository
                .CreateAsync(resource);
        }

        // =====================================
        // UPDATE RESOURCE
        // =====================================

        public async Task<bool> UpdateAsync(
            int resourceId,
            UpdateResourceDto dto)
        {
            ValidateResource(
                dto.CourseId,
                dto.Title,
                dto.ResourceUrl);

            var resource = new Resource
            {
                ResourceId = resourceId,

                CourseId = dto.CourseId,

                Title = dto.Title.Trim(),

                ResourceUrl = dto.ResourceUrl.Trim()
            };

            return await _resourceRepository
                .UpdateAsync(resource);
        }

        // =====================================
        // DELETE RESOURCE
        // =====================================

        public async Task<bool> DeleteAsync(
            int resourceId)
        {
            return await _resourceRepository
                .DeleteAsync(resourceId);
        }

        // =====================================
        // BUSINESS VALIDATION
        // =====================================

        private static void ValidateResource(
            int courseId,
            string title,
            string resourceUrl)
        {
            if (courseId <= 0)
            {
                throw new BusinessValidationException(
                    "Select a valid course.");
            }

            if (string.IsNullOrWhiteSpace(title)
                || title.Trim().Length < 2
                || title.Length > 200)
            {
                throw new BusinessValidationException(
                    "Resource title must contain 2 to 200 characters.");
            }

            if (string.IsNullOrWhiteSpace(resourceUrl)
                || resourceUrl.Length > 2048)
            {
                throw new BusinessValidationException(
                    "Enter a valid resource URL.");
            }

            if (!Uri.TryCreate(
                    resourceUrl.Trim(),
                    UriKind.Absolute,
                    out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp
                    && uri.Scheme != Uri.UriSchemeHttps)
                || string.IsNullOrWhiteSpace(uri.Host))
            {
                throw new BusinessValidationException(
                    "Resource URL must be a valid HTTP or HTTPS URL.");
            }
        }

        // =====================================
        // MODEL TO DTO MAPPING
        // =====================================

        private static ResourceResponseDto
            MapResourceResponse(Resource resource)
        {
            return new ResourceResponseDto
            {
                ResourceId = resource.ResourceId,

                CourseId = resource.CourseId,

                CourseName = resource.CourseName,

                Title = resource.Title,

                ResourceUrl = resource.ResourceUrl,

                CreatedAt = resource.CreatedAt
            };
        }
    }
}
