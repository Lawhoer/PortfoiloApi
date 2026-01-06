using Portfoilo.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IContactMessageRepository : IGenericRepository<ContactMessage>
	{
		Task<List<ContactMessage>> GetByProfileIdAsync(int profileId);
		Task<List<ContactMessage>> GetUnreadMessagesAsync(int profileId);
		Task<int> GetUnreadCountAsync(int profileId);
		Task MarkAsReadAsync(int messageId);
		Task<List<ContactMessage>> GetRecentMessagesAsync(int profileId, int count);
	}
}
