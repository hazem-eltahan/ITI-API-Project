using ECommerceAPI.BLL;
using ECommerceAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryManager _categoryManager;

        public CategoriesController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<GeneralResult<IEnumerable<CategoryReadDto>>>> GetAll()
        {
            var result = await _categoryManager.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> GetById([FromRoute] int id)
        {
            var result = await _categoryManager.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> Create([FromBody] CategoryCreateDto dto)
        {
            var result = await _categoryManager.CreateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> Update([FromRoute] int id, [FromBody] CategoryEditDto dto)
        {
            dto.Id = id;
            var result = await _categoryManager.UpdateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult>> Delete([FromRoute] int id)
        {
            var result = await _categoryManager.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("{id:int}/image")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> UploadImage([FromRoute] int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(GeneralResult.Fail("No file provided."));

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(ext))
                return BadRequest(GeneralResult.Fail("Invalid file type. Allowed: jpg, jpeg, png, webp."));

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "categories");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            var imagePath = $"/images/categories/{fileName}";
            var result = await _categoryManager.UpdateImageAsync(id, imagePath);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
