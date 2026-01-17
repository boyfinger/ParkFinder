using AutoMapper;
using Core.Interfaces.Services;
using Core.Models.Request.ProductRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Configurations.Authorization.AuthorizationAttributes;
using Presentation.Models.Presenter.Product;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ProductController(IProductService productService, IMapper mapper)
        : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetProduct([FromQuery] GetProductPresenter pre)
        {
            var model = mapper.Map<GetProductRequest>(pre);
            var response = await productService.GetProduct(model);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var response = await productService.GetProductById(id);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct(ProductFormPresenter pre)
        {
            var model = mapper.Map<AddProductRequest>(pre);
            await productService.AddProductAsync(model);
          
            return Ok(model);
        }
        
        [RoleAuthorization("admin")]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateProduct(ProductFormPresenter pre)
        {
            var model = mapper.Map<AddProductRequest>(pre);
            await productService.UpdateProductAsync(model);
            return Ok(model);
        }

        [AllowAnonymous]
        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
     
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Ok(new { Image = $"/images/{fileName}" });
            }
            catch (Exception ex)
            {
                
                Console.WriteLine("File upload error: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}