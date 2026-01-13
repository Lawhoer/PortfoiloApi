using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class ContactMessageManager : GenericManager<ContactMessage>, IContactMessageService
	{
		private readonly IContactMessageRepository _contactMessageRepository;

		public ContactMessageManager(IContactMessageRepository contactMessageRepository) : base(contactMessageRepository)
		{
			_contactMessageRepository = contactMessageRepository;
		}

		public async Task<List<ContactMessage>> GetByProfileIdAsync(int profileId)
		{
			return await _contactMessageRepository.GetByProfileIdAsync(profileId);
		}

		public async Task<List<ContactMessage>> GetUnreadMessagesAsync(int profileId)
		{
			return await _contactMessageRepository.GetUnreadMessagesAsync(profileId);
		}

		public async Task<int> GetUnreadCountAsync(int profileId)
		{
			return await _contactMessageRepository.GetUnreadCountAsync(profileId);
		}

		public async Task MarkAsReadAsync(int messageId)
		{
			var exists = await _contactMessageRepository.AnyEntityAsync<ContactMessage>(messageId);
			if (!exists)
				throw new NotFoundException($"{messageId} ID'li mesaj bulunamadý.");
			await _contactMessageRepository.MarkAsReadAsync(messageId);
		}

		public async Task<List<ContactMessage>> GetRecentMessagesAsync(int profileId, int count)
		{
			return await _contactMessageRepository.GetRecentMessagesAsync(profileId, count);
		}
	}
}
