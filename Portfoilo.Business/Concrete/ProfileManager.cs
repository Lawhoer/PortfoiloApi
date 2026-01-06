using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.Business.Concrete
{
	public class ProfileManager : GenericManager<Profile>, IProfileService
	{
		private readonly IProfileRepository _profileRepository;

		public ProfileManager(IProfileRepository profileRepository) : base(profileRepository)
		{
			_profileRepository = profileRepository;
		}

		public async Task<Profile?> GetWithAllRelationsAsync(int id)
		{
			return await _profileRepository.GetWithAllRelationsAsync(id);
		}

		public async Task<Profile?> GetWithCareersAsync(int id)
		{
			return await _profileRepository.GetWithCareersAsync(id);
		}

		public async Task<Profile?> GetWithProjectsAsync(int id)
		{
			return await _profileRepository.GetWithProjectsAsync(id);
		}

		public async Task<Profile?> GetWithStatsAsync(int id)
		{
			return await _profileRepository.GetWithStatsAsync(id);
		}

		public async Task<Profile?> GetWithPlaylistsAsync(int id)
		{
			return await _profileRepository.GetWithPlaylistsAsync(id);
		}

		public async Task<Profile?> GetWithMessagesAsync(int id)
		{
			return await _profileRepository.GetWithMessagesAsync(id);
		}

		public async Task<Profile?> GetWithSocialsAsync(int id)
		{
			return await _profileRepository.GetWithSocialsAsync(id);
		}
	}
}
