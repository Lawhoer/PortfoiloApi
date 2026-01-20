using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface ISocialService : IGenericService<SocialDTO, SocialCreateDTO, SocialUpdateDTO>
	{
		Task<List<SocialDTO>> GetByProfileIdAsync(int profileId);
		Task<SocialDTO?> GetByPlatformNameAsync(int profileId, string platformName);
	}
}
