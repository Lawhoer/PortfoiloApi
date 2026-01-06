using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface ISocialService : IGenericService<Social>
	{
		Task<List<Social>> GetByProfileIdAsync(int profileId);
		Task<Social?> GetByPlatformNameAsync(int profileId, string platformName);
	}
}
