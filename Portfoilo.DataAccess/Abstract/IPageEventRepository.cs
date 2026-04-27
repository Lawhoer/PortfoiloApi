using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.DataAccess.Abstract
{
    public interface IPageEventRepository : IGenericRepository<PageEvent>
    {
        Task<List<PageEvent>> GetBySessionIdAsync(string sessionId);
        Task<List<PageEvent>> GetByEventTypeAsync(EventType eventType);
        Task<List<PageEvent>> GetByPagePathAsync(string pagePath);
        Task<List<PageEvent>> GetByDateRangeAsync(DateTime from, DateTime to);
        Task<int> DeleteOlderThanAsync(DateTime cutoff);

        Task<PageViewAnalyticsDTO> GetPageViewAnalyticsAsync();
        Task<List<ProjectClickAnalyticsDTO>> GetProjectClickAnalyticsAsync();
        Task<List<SocialClickAnalyticsDTO>> GetSocialClickAnalyticsAsync();
        Task<int> GetUniqueSessionCountAsync();
    }
}
