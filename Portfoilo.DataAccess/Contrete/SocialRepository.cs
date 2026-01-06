using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class SocialRepository : GenericRepository<Social>, ISocialRepository
	{
		public SocialRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<Social?> GetByPlatformNameAsync(int profileId, string platformName)
		{
			return await _context.Socials
				.Where(s => s.ProfileID == profileId && s.PlatformName == platformName)
				.AsNoTracking()
				.FirstOrDefaultAsync();
		}

		public async Task<List<Social>> GetByProfileIdAsync(int profileId)
		{
			return await _context.Socials
				.Where(s => s.ProfileID == profileId)
				.AsNoTracking()
				.ToListAsync();
		}
	}
}
