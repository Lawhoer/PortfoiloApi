using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class ContactMessageRepository : GenericRepository<ContactMessage>, IContactMessageRepository
	{
		public ContactMessageRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<List<ContactMessage>> GetByProfileIdAsync(int profileId)
		{
			return await _context.ContactMessages
				.Where(m => m.ProfileID == profileId)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<ContactMessage>> GetRecentMessagesAsync(int profileId, int count)
		{
			return await _context.ContactMessages
				.Where(m => m.ProfileID == profileId)
				.OrderByDescending(m => m.Created_at)
				.Take(count)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<int> GetUnreadCountAsync(int profileId)
		{
			return await _context.ContactMessages
				.CountAsync(m => m.ProfileID == profileId && m.is_read == false);
		}

		public async Task<List<ContactMessage>> GetUnreadMessagesAsync(int profileId)
		{
			return await _context.ContactMessages
				.Where(m => m.ProfileID == profileId && m.is_read == false)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task MarkAsReadAsync(int messageId)
		{
			var message = await _context.ContactMessages.FindAsync(messageId);
			if (message != null)
			{
				message.is_read = true;
				await _context.SaveChangesAsync();
			}
		}
	}
}
