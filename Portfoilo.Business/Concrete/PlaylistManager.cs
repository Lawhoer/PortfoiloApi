using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.Business.Concrete
{
	public class PlaylistManager : GenericManager<Playlist>, IPlaylistService
	{
		private readonly IPlaylistRepository _playlistRepository;

		public PlaylistManager(IPlaylistRepository playlistRepository) : base(playlistRepository)
		{
			_playlistRepository = playlistRepository;
		}

		public async Task<List<Playlist>> GetByProfileIdAsync(int profileId)
		{
			return await _playlistRepository.GetByProfileIdAsync(profileId);
		}

		public async Task<List<Playlist>> GetActiveByProfileIdAsync(int profileId)
		{
			return await _playlistRepository.GetActiveByProfileIdAsync(profileId);
		}

		public async Task<List<Playlist>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _playlistRepository.GetByProfileIdOrderedAsync(profileId);
		}
	}
}
