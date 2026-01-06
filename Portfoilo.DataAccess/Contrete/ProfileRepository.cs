using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class ProfileRepository : GenericRepository<Profile>, IProfileRepository
	{
		public ProfileRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<Profile?> GetWithAllRelationsAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.Careers)
				.Include(p => p.Projects).ThenInclude(pr => pr.ProjectImages)
				.Include(p => p.Stats)
				.Include(p => p.Playlists)
				.Include(p => p.ContactMessages)
				.Include(p => p.Socials)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Profile?> GetWithCareersAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.Careers)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Profile?> GetWithMessagesAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.ContactMessages)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Profile?> GetWithPlaylistsAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.Playlists)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Profile?> GetWithProjectsAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.Projects).ThenInclude(pr => pr.ProjectImages)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Profile?> GetWithSocialsAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.Socials)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Profile?> GetWithStatsAsync(int id)
		{
			return await _context.Profiles
				.Include(p => p.Stats)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == id);
		}
	}
}
