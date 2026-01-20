using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class CareerManager : GenericManager<Career, CareerDTO, CareerCreateDTO, CareerUpdateDTO>, ICareerService
	{
		private readonly ICareerRepository _careerRepository;

		public CareerManager(ICareerRepository careerRepository, IMapper mapper) : base(careerRepository, mapper)
		{
			_careerRepository = careerRepository;
		}

		public async Task<List<CareerDTO>> GetByProfileIdAsync(int profileId)
		{
			var entities = await _careerRepository.GetByProfileIdAsync(profileId);
			return _mapper.Map<List<CareerDTO>>(entities);
		}

		public async Task<List<CareerDTO>> GetByProfileIdOrderedAsync(int profileId)
		{
			var entities = await _careerRepository.GetByProfileIdOrderedAsync(profileId);
			return _mapper.Map<List<CareerDTO>>(entities);
		}

		public async Task<CareerDTO?> GetCurrentJobAsync(int profileId)
		{
			var entity = await _careerRepository.GetCurrentJobAsync(profileId);
			if (entity == null)
				throw new NotFoundException($"{profileId} ID'li profil için mevcut iþ bulunamadý.");
			return _mapper.Map<CareerDTO>(entity);
		}
	}
}
