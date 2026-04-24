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
        Task DeleteOlderThanAsync(DateTime cutoff);

        Task<PageViewAnalyticsDTO> GetPageViewAnalyticsAsync();
        Task<List<ProjectClickAnalyticsDTO>> GetProjectClickAnalyticsAsync();
        Task<int> GetUniqueSessionCountAsync();
    }
}
