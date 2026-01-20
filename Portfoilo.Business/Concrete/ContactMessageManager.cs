using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class ContactMessageManager : GenericManager<ContactMessage, ContactMessageDTO, ContactMessageCreateDTO, ContactMessageUpdateDTO>, IContactMessageService
	{
		private readonly IContactMessageRepository _contactMessageRepository;

		public ContactMessageManager(IContactMessageRepository contactMessageRepository, IMapper mapper) : base(contactMessageRepository, mapper)
		{
			_contactMessageRepository = contactMessageRepository;
		}

		public async Task<List<ContactMessageDTO>> GetByProfileIdAsync(int profileId)
		{
			var entities = await _contactMessageRepository.GetByProfileIdAsync(profileId);
			return _mapper.Map<List<ContactMessageDTO>>(entities);
		}

		public async Task<List<ContactMessageDTO>> GetUnreadMessagesAsync(int profileId)
		{
			var entities = await _contactMessageRepository.GetUnreadMessagesAsync(profileId);
			return _mapper.Map<List<ContactMessageDTO>>(entities);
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

		public async Task<List<ContactMessageDTO>> GetRecentMessagesAsync(int profileId, int count)
		{
			var entities = await _contactMessageRepository.GetRecentMessagesAsync(profileId, count);
			return _mapper.Map<List<ContactMessageDTO>>(entities);
		}
	}
}
