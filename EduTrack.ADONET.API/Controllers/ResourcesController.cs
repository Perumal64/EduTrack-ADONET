
using System.ComponentModel.DataAnnotations;
using EduTrack.ADONET.API.Constants;
using EduTrack.ADONET.API.DTOs.Resources;
using EduTrack.ADONET.API.Exceptions;
using EduTrack.ADONET.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.ADONET.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(
        Roles = Roles.Student + "," + Roles.Teacher)]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceService
            _resourceService;

        public ResourcesController(
            IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        // =====================================
        // GET ALL RESOURCES
        // GET: api/resources
        // GET: api/resources?courseId=1
        // =====================================

        [HttpGet]
        public async Task<
            ActionResult<List<ResourceResponseDto>>>
            GetAll(
                [FromQuery]
                [Range(1, int.MaxValue)]
                int? courseId = null)
        {
            var resources =
                await _resourceService
                    .GetAllAsync(courseId);

            return Ok(resources);
        }

        // =====================================
        // GET RESOURCE BY ID
        // GET: api/resources/1
        // =====================================

        [HttpGet("{id:int:min(1)}")]
        public async Task<
            ActionResult<ResourceResponseDto>>
            GetById(int id)
        {
            var resource =
                await _resourceService.GetByIdAsync(id);

            if (resource == null)
            {
                return NotFound(new
                {
                    message = "Resource not found."
                });
            }

            return Ok(resource);
        }

        // =====================================
        // CREATE RESOURCE
        // POST: api/resources
        // Teacher only
        // =====================================

        [HttpPost]
        [Authorize(Roles = Roles.Teacher)]
        public async Task<IActionResult> Create(
            CreateResourceDto dto)
        {
            try
            {
                int resourceId =
                    await _resourceService
                        .CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = resourceId },
                    new
                    {
                        message =
                            "Resource created successfully.",

                        resourceId = resourceId
                    });
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // =====================================
        // UPDATE RESOURCE
        // PUT: api/resources/1
        // Teacher only
        // =====================================

        [HttpPut("{id:int:min(1)}")]
        [Authorize(Roles = Roles.Teacher)]
        public async Task<IActionResult> Update(
            int id,
            UpdateResourceDto dto)
        {
            try
            {
                bool updated =
                    await _resourceService
                        .UpdateAsync(id, dto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Resource not found."
                    });
                }

                return NoContent();
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // =====================================
        // DELETE RESOURCE
        // DELETE: api/resources/1
        // Teacher only
        // =====================================

        [HttpDelete("{id:int:min(1)}")]
        [Authorize(Roles = Roles.Teacher)]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _resourceService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Resource not found."
                });
            }

            return NoContent();
        }
    }
}
