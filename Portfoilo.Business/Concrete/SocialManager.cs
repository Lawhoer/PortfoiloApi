using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class SocialManager : GenericManager<Social, SocialDTO, SocialCreateDTO, SocialUpdateDTO>, ISocialService
	{
		private readonly ISocialRepository _socialRepository;
		private readonly IMapper _mapper;

		public SocialManager(ISocialRepository socialRepository, IMapper mapper) : base(socialRepository, mapper)
		{
			_socialRepository = socialRepository;
			_mapper = mapper;
		}

		public async Task<List<SocialDTO>> GetByProfileIdAsync(int profileId)
		{
			var entities = await _socialRepository.GetByProfileIdAsync(profileId);
			return _mapper.Map<List<SocialDTO>>(entities);
		}

		public async Task<SocialDTO?> GetByPlatformNameAsync(int profileId, string platformName)
		{
			var entity = await _socialRepository.GetByPlatformNameAsync(profileId, platformName);
			if (entity == null)
				throw new NotFoundException($"'{platformName}' platformu bulunamadý.");
			return _mapper.Map<SocialDTO>(entity);
		}
	}
}
