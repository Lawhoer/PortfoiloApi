using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;

namespace Portfoilo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IUploadedFileService _fileService;
        private readonly IWebHostEnvironment _env;

        public FilesController(IUploadedFileService fileService, IWebHostEnvironment env)
        {
            _fileService = fileService;
            _env = env;
        }

        // ========== OKUMA İŞLEMLERİ (Herkese Açık) ==========

        /// <summary>
        /// Tüm aktif (silinmemiş) dosyaları listeler.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _fileService.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// ID'ye göre dosya bilgisi döndürür (silinmemiş).
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _fileService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Belirtilen profile ait silinmemiş dosyaları listeler.
        /// </summary>
        [HttpGet("ByProfile/{profileId}")]
        public async Task<IActionResult> GetByProfileId(int profileId)
        {
            var result = await _fileService.GetByProfileIdAsync(profileId);
            return Ok(result);
        }

        /// <summary>
        /// Belirtilen profile ait tüm dosyaları (silinmişler dahil) listeler. (Admin)
        /// </summary>
        [HttpGet("ByProfile/{profileId}/All")]
        //[Authorize]
        public async Task<IActionResult> GetByProfileIdWithDeleted(int profileId)
        {
            var result = await _fileService.GetByProfileIdWithDeletedAsync(profileId);
            return Ok(result);
        }

        // gereksiz şimdilik cünkü özel dosya iletmiyoruz
        /// <summary>
        /// Görsel dosyayı doğrudan döndürür. Örnek: GET /api/files/image/abc123.jpg
        /// </summary>
        [HttpGet("image/{filename}")]
        public IActionResult GetImage(string filename)
        {
            var webRootPath = _env.WebRootPath
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var filePath = Path.Combine(webRootPath, "files", "images", filename);

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { Message = "Resim bulunamadı." });

            var ext = Path.GetExtension(filename).ToLowerInvariant();
            var contentType = ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png"            => "image/png",
                ".gif"            => "image/gif",
                ".webp"           => "image/webp",
                ".svg"            => "image/svg+xml",
                ".bmp"            => "image/bmp",
                ".ico"            => "image/x-icon",
                _                 => "application/octet-stream"
            };

            var stream = System.IO.File.OpenRead(filePath);
            return File(stream, contentType);
        }

        // ========== YAZMA İŞLEMLERİ (Korumalı) ==========

        /// <summary>
        /// Dosya yükler. Uzantısına göre otomatik klasöre kaydeder.
        /// Desteklenen kategoriler: images, audio, video, documents, other
        /// </summary>
        [HttpPost("upload")]
        //[Authorize]
        [RequestSizeLimit(104_857_600)] // 100 MB
        public async Task<IActionResult> Upload([FromForm] int profileId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "Dosya boş olamaz." });

            var webRootPath = _env.WebRootPath
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            await using var stream = file.OpenReadStream();
            var result = await _fileService.UploadAsync(profileId, stream, file.FileName, file.Length, webRootPath);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Dosyayı soft-delete yapar (fiziksel dosyaya dokunmaz). (Admin)
        /// </summary>
        [HttpDelete("{id}")]
        //[Authorize]
        public async Task<IActionResult> SoftDelete(int id)
        {
            await _fileService.SoftDeleteAsync(id);
            return Ok(new { Message = "Dosya silindi (soft delete)." });
        }

        /// <summary>
        /// Dosyayı hem DB'den hem sunucudan kalıcı olarak siler. (Admin)
        /// </summary>
        [HttpDelete("{id}/permanent")]
        //[Authorize]
        public async Task<IActionResult> PermanentDelete(int id)
        {
            var webRootPath = _env.WebRootPath
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            await _fileService.DeleteAsync(id, webRootPath);
            return NoContent();
        }
    }
}
