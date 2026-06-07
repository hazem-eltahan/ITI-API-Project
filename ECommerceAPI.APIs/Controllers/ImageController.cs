using ECommerceAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/image")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    public class ImageController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<ActionResult<GeneralResult<string>>> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(GeneralResult.Fail("No file provided."));

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(ext))
                return BadRequest(GeneralResult.Fail("Invalid file type. Allowed: jpg, jpeg, png, webp."));

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "uploads");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            var imagePath = $"/images/uploads/{fileName}";
            return Ok(GeneralResult<string>.SuccessResult(imagePath, "Image uploaded successfully."));
        }
    }
}
