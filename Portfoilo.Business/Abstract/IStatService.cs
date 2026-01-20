using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IStatService : IGenericService<StatDTO, StatCreateDTO, StatUpdateDTO>
	{
		Task<List<StatDTO>> GetByProfileIdAsync(int profileId);
		Task<List<StatDTO>> GetByProfileIdOrderedAsync(int profileId);
	}
}
