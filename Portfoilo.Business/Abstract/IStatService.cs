using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IStatService : IGenericService<Stat>
	{
		Task<List<Stat>> GetByProfileIdAsync(int profileId);
		Task<List<Stat>> GetByProfileIdOrderedAsync(int profileId);
	}
}
