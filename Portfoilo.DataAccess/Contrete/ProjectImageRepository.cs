using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class ProjectImageRepository : GenericRepository<ProjectImage>, IProjectImageRepository
	{
		public ProjectImageRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task DeleteByProjectIdAsync(int projectId)
		{
			var images = await _context.ProjectImages
				.Where(x => x.ProjectID == projectId)
				.ToListAsync();
			_context.ProjectImages.RemoveRange(images);
			await _context.SaveChangesAsync();
		}

		public async Task<List<ProjectImage>> GetByProjectIdAsync(int projectId)
		{
			return await _context.ProjectImages
				.Where(x => x.ProjectID == projectId)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<ProjectImage>> GetByProjectIdOrderedAsync(int projectId)
		{
			return await _context.ProjectImages
				.Where(x => x.ProjectID == projectId)
				.OrderBy(x => x.DisplayOrder)
				.AsNoTracking()
				.ToListAsync();
		}
	}
}
