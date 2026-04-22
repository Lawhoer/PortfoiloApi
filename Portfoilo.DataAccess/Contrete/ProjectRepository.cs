using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Contrete
{
	public class ProjectRepository : GenericRepository<Project>, IProjectRepository
	{
		public ProjectRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task<List<Project>> GetByProfileIdAsync(int profileId)
		{
			return await _context.Projects
				.Where(p => p.ProfileID == profileId)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Project>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _context.Projects
				.Where(p => p.ProfileID == profileId)
				.OrderBy(p => p.DisplayOrder)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Project>> GetRecentProjectsAsync(int profileId, int count)
		{
			return await _context.Projects
				.Where(p => p.ProfileID == profileId)
				.OrderByDescending(p => p.Id)
				.Take(count)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<Project?> GetWithImagesAsync(int projectId)
		{
			return await _context.Projects
				.Include(p => p.ProjectImages)
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.Id == projectId);
		}

		public async Task<List<Project>> GetPublishedByProfileIdAsync(int profileId)
		{
			return await _context.Projects
				.Where(p => p.ProfileID == profileId && p.IsPublished)
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<Project>> GetPublishedByProfileIdOrderedAsync(int profileId)
		{
			return await _context.Projects
				.Where(p => p.ProfileID == profileId && p.IsPublished)
				.OrderBy(p => p.DisplayOrder)
				.AsNoTracking()
				.ToListAsync();
		}
	}
}
