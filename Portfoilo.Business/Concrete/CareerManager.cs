using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class CareerManager : GenericManager<Career>, ICareerService
	{
		private readonly ICareerRepository _careerRepository;

		public CareerManager(ICareerRepository careerRepository) : base(careerRepository)
		{
			_careerRepository = careerRepository;
		}

		public async Task<List<Career>> GetByProfileIdAsync(int profileId)
		{
			return await _careerRepository.GetByProfileIdAsync(profileId);
		}

		public async Task<List<Career>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _careerRepository.GetByProfileIdOrderedAsync(profileId);
		}

		public async Task<Career> GetCurrentJobAsync(int profileId)
		{
			var result = await _careerRepository.GetCurrentJobAsync(profileId);
			if (result == null)
				throw new NotFoundException($"{profileId} ID'li profil için mevcut iþ bulunamadý.");
			return result;
		}
	}
}
