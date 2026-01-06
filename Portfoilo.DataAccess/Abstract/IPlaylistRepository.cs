using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IPlaylistRepository : IGenericRepository<Playlist>
	{
		Task<List<Playlist>> GetByProfileIdAsync(int profileId);
		Task<List<Playlist>> GetActiveByProfileIdAsync(int profileId);
		Task<List<Playlist>> GetByProfileIdOrderedAsync(int profileId);
	}
}
