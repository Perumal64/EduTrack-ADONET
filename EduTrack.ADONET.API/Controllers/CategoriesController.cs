
using EduTrack.ADONET.API.Constants;
using EduTrack.ADONET.API.DTOs.Categories;
using EduTrack.ADONET.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduTrack.ADONET.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(
        Roles = Roles.Student + "," + Roles.Teacher)]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService
            _categoryService;

        public CategoriesController(
            ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>>
            GetAllCategories()
        {
            var categories =
                await _categoryService.GetAllAsync();

            return Ok(categories);
        }
    }
}
