using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
    public interface IPageEventService
    {
        Task<List<PageEventDTO>> GetAllAsync();
        Task<PageEventDTO> GetByIdAsync(int id);
        Task<List<PageEventDTO>> GetBySessionIdAsync(string sessionId);
        Task<List<PageEventDTO>> GetByEventTypeAsync(EventType eventType);
        Task<List<PageEventDTO>> GetByPagePathAsync(string pagePath);
        Task<List<PageEventDTO>> GetByDateRangeAsync(DateTime from, DateTime to);
        Task<PageEventDTO> TrackAsync(PageEventCreateDTO dto, string? ipAddress, string? userAgent);
        Task<List<PageEventDTO>> TrackBatchAsync(PageEventBatchCreateDTO dto, string? ipAddress, string? userAgent);
        Task<int> DeleteOlderThanAsync(DateTime cutoff);
        Task DeleteAsync(int id);

        Task<AnalyticsSummaryDTO> GetAnalyticsSummaryAsync();
        Task<PageViewAnalyticsDTO> GetPageViewAnalyticsAsync();
        Task<List<ProjectClickAnalyticsDTO>> GetProjectClickAnalyticsAsync();
        Task<List<SocialClickAnalyticsDTO>> GetSocialClickAnalyticsAsync();
    }
}
