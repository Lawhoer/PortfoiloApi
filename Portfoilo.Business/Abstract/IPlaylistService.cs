using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IPlaylistService : IGenericService<PlaylistDTO, PlaylistCreateDTO, PlaylistUpdateDTO>
	{
		Task<List<PlaylistDTO>> GetByProfileIdAsync(int profileId);
		Task<List<PlaylistDTO>> GetActiveByProfileIdAsync(int profileId);
		Task<List<PlaylistDTO>> GetByProfileIdOrderedAsync(int profileId);
	}
}
