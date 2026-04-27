using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Helpers;

namespace Portfoilo.DataAccess.Contrete
{
    public class PageEventRepository : GenericRepository<PageEvent>, IPageEventRepository
    {
        public PageEventRepository(PortfoiloDbContext context) : base(context)
        {
        }

        public async Task<List<PageEvent>> GetBySessionIdAsync(string sessionId)
        {
            return await _context.PageEvents
                .Where(x => x.SessionId == sessionId)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<PageEvent>> GetByEventTypeAsync(EventType eventType)
        {
            return await _context.PageEvents
                .Where(x => x.EventType == eventType)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<PageEvent>> GetByPagePathAsync(string pagePath)
        {
            return await _context.PageEvents
                .Where(x => x.PagePath == pagePath)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<PageEvent>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            return await _context.PageEvents
                .Where(x => x.CreatedAt >= from && x.CreatedAt <= to)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> DeleteOlderThanAsync(DateTime cutoff)
        {
            return await _context.PageEvents
                .Where(x => x.CreatedAt < cutoff)
                .ExecuteDeleteAsync();
        }

        public async Task<PageViewAnalyticsDTO> GetPageViewAnalyticsAsync()
        {
            var now = TimeHelper.NowIstanbul;
            var todayStart = now.Date;
            var weekStart = todayStart.AddDays(-(int)now.DayOfWeek);
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var yearStart = new DateTime(now.Year, 1, 1);
            var thirtyDaysAgo = todayStart.AddDays(-29);

            var q = _context.PageEvents.Where(x => x.EventType == EventType.PageView);

            var totals = new PeriodStatDTO
            {
                Today     = await q.CountAsync(x => x.CreatedAt >= todayStart),
                ThisWeek  = await q.CountAsync(x => x.CreatedAt >= weekStart),
                ThisMonth = await q.CountAsync(x => x.CreatedAt >= monthStart),
                ThisYear  = await q.CountAsync(x => x.CreatedAt >= yearStart),
                AllTime   = await q.CountAsync()
            };

            var dailyRaw = await q
                .Where(x => x.CreatedAt >= thirtyDaysAgo)
                .GroupBy(x => x.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var last30Days = Enumerable.Range(0, 30)
                .Select(i => todayStart.AddDays(-29 + i))
                .Select(d => new DailyCountDTO
                {
                    Date  = DateOnly.FromDateTime(d),
                    Count = dailyRaw.FirstOrDefault(r => r.Date == d)?.Count ?? 0
                })
                .ToList();

            return new PageViewAnalyticsDTO { Totals = totals, Last30Days = last30Days };
        }

        public async Task<List<ProjectClickAnalyticsDTO>> GetProjectClickAnalyticsAsync()
        {
            var now = TimeHelper.NowIstanbul;
            var todayStart = now.Date;
            var weekStart = todayStart.AddDays(-(int)now.DayOfWeek);
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var yearStart = new DateTime(now.Year, 1, 1);

            // Her session+project kombinasyonunun ilk tıklama zamanını al
            var uniqueClicks = await _context.PageEvents
                .Where(x => x.EventType == EventType.ProjectClick && x.ProjectId != null)
                .GroupBy(x => new { x.ProjectId, x.SessionId })
                .Select(g => new
                {
                    ProjectId  = g.Key.ProjectId!.Value,
                    FirstClick = g.Min(x => x.CreatedAt)
                })
                .ToListAsync();

            return uniqueClicks
                .GroupBy(x => x.ProjectId)
                .Select(g => new ProjectClickAnalyticsDTO
                {
                    ProjectId = g.Key,
                    UniqueClicks = new PeriodStatDTO
                    {
                        Today     = g.Count(x => x.FirstClick >= todayStart),
                        ThisWeek  = g.Count(x => x.FirstClick >= weekStart),
                        ThisMonth = g.Count(x => x.FirstClick >= monthStart),
                        ThisYear  = g.Count(x => x.FirstClick >= yearStart),
                        AllTime   = g.Count()
                    }
                })
                .ToList();
        }

        public async Task<List<SocialClickAnalyticsDTO>> GetSocialClickAnalyticsAsync()
        {
            var now = TimeHelper.NowIstanbul;
            var todayStart = now.Date;
            var weekStart = todayStart.AddDays(-(int)now.DayOfWeek);
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var yearStart = new DateTime(now.Year, 1, 1);

            var uniqueClicks = await _context.PageEvents
                .Where(x => x.EventType == EventType.Click && x.SocialId != null)
                .GroupBy(x => new { x.SocialId, x.SessionId })
                .Select(g => new
                {
                    SocialId   = g.Key.SocialId!.Value,
                    FirstClick = g.Min(x => x.CreatedAt)
                })
                .ToListAsync();

            return uniqueClicks
                .GroupBy(x => x.SocialId)
                .Select(g => new SocialClickAnalyticsDTO
                {
                    SocialId = g.Key,
                    UniqueClicks = new PeriodStatDTO
                    {
                        Today     = g.Count(x => x.FirstClick >= todayStart),
                        ThisWeek  = g.Count(x => x.FirstClick >= weekStart),
                        ThisMonth = g.Count(x => x.FirstClick >= monthStart),
                        ThisYear  = g.Count(x => x.FirstClick >= yearStart),
                        AllTime   = g.Count()
                    }
                })
                .ToList();
        }

        public async Task<int> GetUniqueSessionCountAsync()
        {
            return await _context.PageEvents
                .Select(x => x.SessionId)
                .Distinct()
                .CountAsync();
        }
    }
}
