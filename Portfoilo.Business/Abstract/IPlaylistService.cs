using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IPlaylistService : IGenericService<Playlist>
	{
		Task<List<Playlist>> GetByProfileIdAsync(int profileId);
		Task<List<Playlist>> GetActiveByProfileIdAsync(int profileId);
		Task<List<Playlist>> GetByProfileIdOrderedAsync(int profileId);
	}
}
