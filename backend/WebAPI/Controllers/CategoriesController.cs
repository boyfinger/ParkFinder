using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CategoriesController(ICategoryService cateService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllCategory()
        {
            var categories = await cateService.GetCategories();
            return Ok(categories);
        }
        [AllowAnonymous]
        [HttpGet("root-categories")]
        public async Task<IActionResult> GetRootCategories()
        {
            var categories = await cateService.GetRootCategories();
            return Ok(categories);
        }

    }
}
