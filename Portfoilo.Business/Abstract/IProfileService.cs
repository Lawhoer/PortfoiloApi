using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IProfileService : IGenericService<Profile>
	{
		Task<Profile?> GetWithAllRelationsAsync(int id);
		Task<Profile?> GetWithCareersAsync(int id);
		Task<Profile?> GetWithProjectsAsync(int id);
		Task<Profile?> GetWithStatsAsync(int id);
		Task<Profile?> GetWithPlaylistsAsync(int id);
		Task<Profile?> GetWithMessagesAsync(int id);
		Task<Profile?> GetWithSocialsAsync(int id);
	}
}
