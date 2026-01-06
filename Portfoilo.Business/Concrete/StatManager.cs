using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.Business.Concrete
{
	public class StatManager : GenericManager<Stat>, IStatService
	{
		private readonly IStatRepository _statRepository;

		public StatManager(IStatRepository statRepository) : base(statRepository)
		{
			_statRepository = statRepository;
		}

		public async Task<List<Stat>> GetByProfileIdAsync(int profileId)
		{
			return await _statRepository.GetByProfileIdAsync(profileId);
		}

		public async Task<List<Stat>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _statRepository.GetByProfileIdOrderedAsync(profileId);
		}
	}
}
