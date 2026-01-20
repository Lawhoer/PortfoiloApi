using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IContactMessageService : IGenericService<ContactMessageDTO, ContactMessageCreateDTO, ContactMessageUpdateDTO>
	{
		Task<List<ContactMessageDTO>> GetByProfileIdAsync(int profileId);
		Task<List<ContactMessageDTO>> GetUnreadMessagesAsync(int profileId);
		Task<int> GetUnreadCountAsync(int profileId);
		Task MarkAsReadAsync(int messageId);
		Task<List<ContactMessageDTO>> GetRecentMessagesAsync(int profileId, int count);
	}
}
