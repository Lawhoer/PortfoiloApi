using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class SocialManager : GenericManager<Social>, ISocialService
	{
		private readonly ISocialRepository _socialRepository;

		public SocialManager(ISocialRepository socialRepository) : base(socialRepository)
		{
			_socialRepository = socialRepository;
		}

		public async Task<List<Social>> GetByProfileIdAsync(int profileId)
		{
			return await _socialRepository.GetByProfileIdAsync(profileId);
		}

		public async Task<Social> GetByPlatformNameAsync(int profileId, string platformName)
		{
			var result = await _socialRepository.GetByPlatformNameAsync(profileId, platformName);
			if (result == null)
				throw new NotFoundException($"'{platformName}' platformu bulunamadý.");
			return result;
		}
	}
}
