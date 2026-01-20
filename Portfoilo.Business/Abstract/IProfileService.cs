using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IProfileService : IGenericService<ProfileDTO, ProfileCreateDTO, ProfileUpdateDTO>
	{
		Task<ProfileFullDTO> GetWithAllRelationsAsync(int id);
		Task<ProfileDTO> GetWithCareersAsync(int id);
		Task<ProfileDTO> GetWithProjectsAsync(int id);
		Task<ProfileDTO> GetWithStatsAsync(int id);
		Task<ProfileDTO> GetWithPlaylistsAsync(int id);
		Task<ProfileDTO> GetWithMessagesAsync(int id);
		Task<ProfileDTO> GetWithSocialsAsync(int id);
	}
}
