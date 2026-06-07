using ECommerceAPI.BLL;
using ECommerceAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductManager _productManager;

        public ProductsController(IProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<GeneralResult<PagedResult<ProductReadDto>>>> GetAll([FromQuery] ProductFilterDto filter)
        {
            var result = await _productManager.GetFilteredAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> GetById([FromRoute] int id)
        {
            var result = await _productManager.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Create([FromBody] ProductCreateDto dto)
        {
            var result = await _productManager.CreateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Update([FromRoute] int id, [FromBody] ProductEditDto dto)
        {
            dto.Id = id;
            var result = await _productManager.UpdateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult>> Delete([FromRoute] int id)
        {
            var result = await _productManager.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("{id:int}/image")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> UploadImage([FromRoute] int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(GeneralResult.Fail("No file provided."));

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(ext))
                return BadRequest(GeneralResult.Fail("Invalid file type. Allowed: jpg, jpeg, png, webp."));

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            var imagePath = $"/images/products/{fileName}";
            var result = await _productManager.UpdateImageAsync(id, imagePath);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
