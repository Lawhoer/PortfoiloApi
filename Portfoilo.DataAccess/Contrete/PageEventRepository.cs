using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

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

        public async Task DeleteOlderThanAsync(DateTime cutoff)
        {
            var old = await _context.PageEvents
                .Where(x => x.CreatedAt < cutoff)
                .ToListAsync();

            _context.PageEvents.RemoveRange(old);
            await _context.SaveChangesAsync();
        }
    }
}
