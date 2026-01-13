using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class ProfileManager : GenericManager<Profile>, IProfileService
	{
		private readonly IProfileRepository _profileRepository;

		public ProfileManager(IProfileRepository profileRepository) : base(profileRepository)
		{
			_profileRepository = profileRepository;
		}

		public async Task<Profile> GetWithAllRelationsAsync(int id)
		{
			var result = await _profileRepository.GetWithAllRelationsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}

		public async Task<Profile> GetWithCareersAsync(int id)
		{
			var result = await _profileRepository.GetWithCareersAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}

		public async Task<Profile> GetWithProjectsAsync(int id)
		{
			var result = await _profileRepository.GetWithProjectsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}

		public async Task<Profile> GetWithStatsAsync(int id)
		{
			var result = await _profileRepository.GetWithStatsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}

		public async Task<Profile> GetWithPlaylistsAsync(int id)
		{
			var result = await _profileRepository.GetWithPlaylistsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}

		public async Task<Profile> GetWithMessagesAsync(int id)
		{
			var result = await _profileRepository.GetWithMessagesAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}

		public async Task<Profile> GetWithSocialsAsync(int id)
		{
			var result = await _profileRepository.GetWithSocialsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return result;
		}
	}
}
