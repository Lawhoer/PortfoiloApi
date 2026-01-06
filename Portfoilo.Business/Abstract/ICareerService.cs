using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface ICareerService : IGenericService<Career>
	{
		Task<List<Career>> GetByProfileIdAsync(int profileId);
		Task<List<Career>> GetByProfileIdOrderedAsync(int profileId);
		Task<Career?> GetCurrentJobAsync(int profileId);
	}
}
