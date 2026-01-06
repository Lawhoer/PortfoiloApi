using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class StatRepository : GenericRepository<Stat>, IStatRepository
	{
		public StatRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<List<Stat>> GetByProfileIdAsync(int profileId)
		{
			return await _context.Stats
				.Where(s => s.ProfileID == profileId)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Stat>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _context.Stats
				.Where(s => s.ProfileID == profileId)
				.OrderBy(s => s.DisplayOrder)
				.AsNoTracking()
				.ToListAsync();
		}
	}
}
