using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Concrete
{
	public class PlaylistManager : GenericManager<Playlist, PlaylistDTO, PlaylistCreateDTO, PlaylistUpdateDTO>, IPlaylistService
	{
		private readonly IPlaylistRepository _playlistRepository;

		public PlaylistManager(IPlaylistRepository playlistRepository, IMapper mapper) : base(playlistRepository, mapper)
		{
			_playlistRepository = playlistRepository;
		}

		public async Task<List<PlaylistDTO>> GetByProfileIdAsync(int profileId)
		{
			var entities = await _playlistRepository.GetByProfileIdAsync(profileId);
			return _mapper.Map<List<PlaylistDTO>>(entities);
		}

		public async Task<List<PlaylistDTO>> GetActiveByProfileIdAsync(int profileId)
		{
			var entities = await _playlistRepository.GetActiveByProfileIdAsync(profileId);
			return _mapper.Map<List<PlaylistDTO>>(entities);
		}

		public async Task<List<PlaylistDTO>> GetByProfileIdOrderedAsync(int profileId)
		{
			var entities = await _playlistRepository.GetByProfileIdOrderedAsync(profileId);
			return _mapper.Map<List<PlaylistDTO>>(entities);
		}
	}
}
