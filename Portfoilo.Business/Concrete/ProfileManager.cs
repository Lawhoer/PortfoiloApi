using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;
using ProfileEntity = Portfoilo.Entities.Profile;

namespace Portfoilo.Business.Concrete
{
	public class ProfileManager : GenericManager<ProfileEntity, ProfileDTO, ProfileCreateDTO, ProfileUpdateDTO>, IProfileService
	{
		private readonly IProfileRepository _profileRepository;

		public ProfileManager(IProfileRepository profileRepository, IMapper mapper) : base(profileRepository, mapper)
		{
			_profileRepository = profileRepository;
		}

		public async Task<ProfileFullDTO> GetWithAllRelationsAsync(int id)
		{
			var result = await _profileRepository.GetWithAllRelationsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileFullDTO>(result);
		}

		public async Task<ProfileDTO> GetWithCareersAsync(int id)
		{
			var result = await _profileRepository.GetWithCareersAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileDTO>(result);
		}

		public async Task<ProfileDTO> GetWithProjectsAsync(int id)
		{
			var result = await _profileRepository.GetWithProjectsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileDTO>(result);
		}

		public async Task<ProfileDTO> GetWithStatsAsync(int id)
		{
			var result = await _profileRepository.GetWithStatsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileDTO>(result);
		}

		public async Task<ProfileDTO> GetWithPlaylistsAsync(int id)
		{
			var result = await _profileRepository.GetWithPlaylistsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileDTO>(result);
		}

		public async Task<ProfileDTO> GetWithMessagesAsync(int id)
		{
			var result = await _profileRepository.GetWithMessagesAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileDTO>(result);
		}

		public async Task<ProfileDTO> GetWithSocialsAsync(int id)
		{
			var result = await _profileRepository.GetWithSocialsAsync(id);
			if (result == null)
				throw new NotFoundException($"{id} ID'li profil bulunamadý.");
			return _mapper.Map<ProfileDTO>(result);
		}
	}
}
