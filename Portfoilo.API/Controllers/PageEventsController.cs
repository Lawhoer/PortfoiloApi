using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PageEventsController : ControllerBase
    {
        private readonly IPageEventService _service;

        public PageEventsController(IPageEventService service)
        {
            _service = service;
        }

        // ========== ANALİTİK (Admin) ==========

        [HttpGet("stats/summary")]
        //[Authorize]
        public async Task<IActionResult> GetSummary()
        {
            var result = await _service.GetAnalyticsSummaryAsync();
            return Ok(result);
        }

        [HttpGet("stats/visits")]
        //[Authorize]
        public async Task<IActionResult> GetPageViewAnalytics()
        {
            var result = await _service.GetPageViewAnalyticsAsync();
            return Ok(result);
        }

        [HttpGet("stats/projectclicks")]
        //[Authorize]
        public async Task<IActionResult> GetProjectClickAnalytics()
        {
            var result = await _service.GetProjectClickAnalyticsAsync();
            return Ok(result);
        }

        [HttpGet("stats/socialclicks")]
        //[Authorize]
        public async Task<IActionResult> GetSocialClickAnalytics()
        {
            var result = await _service.GetSocialClickAnalyticsAsync();
            return Ok(result);
        }

        // ========== OKUMA İŞLEMLERİ (Admin) ==========

        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        //[Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("BySession/{sessionId}")]
        //[Authorize]
        public async Task<IActionResult> GetBySession(string sessionId)
        {
            var result = await _service.GetBySessionIdAsync(sessionId);
            return Ok(result);
        }

        [HttpGet("ByType/{eventType}")]
        //[Authorize]
        public async Task<IActionResult> GetByType(EventType eventType)
        {
            var result = await _service.GetByEventTypeAsync(eventType);
            return Ok(result);
        }

        [HttpGet("ByPath")]
        //[Authorize]
        public async Task<IActionResult> GetByPath([FromQuery] string path)
        {
            var result = await _service.GetByPagePathAsync(path);
            return Ok(result);
        }

        [HttpGet("ByDateRange")]
        //[Authorize]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _service.GetByDateRangeAsync(from, to);
            return Ok(result);
        }

        // ========== YAZMA İŞLEMLERİ (Herkese Açık) ==========

        [HttpPost("track")]
        public async Task<IActionResult> Track([FromBody] PageEventCreateDTO dto)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ua = Request.Headers.UserAgent.ToString();

            var result = await _service.TrackAsync(dto, ip, ua);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("track/batch")]
        public async Task<IActionResult> TrackBatch([FromBody] PageEventBatchCreateDTO dto)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ua = Request.Headers.UserAgent.ToString();

            var results = await _service.TrackBatchAsync(dto, ip, ua);
            return Ok(results);
        }

        // ========== SİLME İŞLEMLERİ (Admin) ==========

        [HttpDelete("{id}")]
        //[Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Belirtilen tarihten eski tüm eventleri siler. Örnek: DELETE /api/pageevents/cleanup?before=2024-01-01
        /// </summary>
        [HttpDelete("cleanup")]
        //[Authorize]
        public async Task<IActionResult> Cleanup([FromQuery] DateTime before)
        {
            var deletedCount = await _service.DeleteOlderThanAsync(before);
            return Ok(new { DeletedCount = deletedCount, Message = $"{before:yyyy-MM-dd} tarihinden eski {deletedCount} event silindi." });
        }
    }
}
