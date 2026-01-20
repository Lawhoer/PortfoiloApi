using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface ICareerService : IGenericService<CareerDTO, CareerCreateDTO, CareerUpdateDTO>
	{
		Task<List<CareerDTO>> GetByProfileIdAsync(int profileId);
		Task<List<CareerDTO>> GetByProfileIdOrderedAsync(int profileId);
		Task<CareerDTO?> GetCurrentJobAsync(int profileId);
	}
}
