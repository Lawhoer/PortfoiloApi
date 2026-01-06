using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class PlaylistRepository : GenericRepository<Playlist>, IPlaylistRepository
	{
		public PlaylistRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<List<Playlist>> GetActiveByProfileIdAsync(int profileId)
		{
			return await _context.Playlists
				.Where(p => p.ProfileID == profileId && p.is_active == true)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Playlist>> GetByProfileIdAsync(int profileId)
		{
			return await _context.Playlists
				.Where(p => p.ProfileID == profileId)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Playlist>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _context.Playlists
				.Where(p => p.ProfileID == profileId)
				.OrderBy(p => p.DisplayOrder)
				.AsNoTracking()
				.ToListAsync();
		}
	}
}
