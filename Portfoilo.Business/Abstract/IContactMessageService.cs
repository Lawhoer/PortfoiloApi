using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IContactMessageService : IGenericService<ContactMessage>
	{
		Task<List<ContactMessage>> GetByProfileIdAsync(int profileId);
		Task<List<ContactMessage>> GetUnreadMessagesAsync(int profileId);
		Task<int> GetUnreadCountAsync(int profileId);
		Task MarkAsReadAsync(int messageId);
		Task<List<ContactMessage>> GetRecentMessagesAsync(int profileId, int count);
	}
}
