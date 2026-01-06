using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class CareerRepository : GenericRepository<Career>, ICareerRepository
	{
		public CareerRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<List<Career>> GetByProfileIdAsync(int profileId)
		{
			return await _context.Careers
				.Where(c => c.ProfileID == profileId)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Career>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _context.Careers
				.Where(c => c.ProfileID == profileId)
				.OrderBy(c => c.DisplayOrder)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<Career?> GetCurrentJobAsync(int profileId)
		{
			return await _context.Careers
				.Where(c => c.ProfileID == profileId && c.EndDate == null)
				.AsNoTracking()
				.FirstOrDefaultAsync();
		}
	}
}
