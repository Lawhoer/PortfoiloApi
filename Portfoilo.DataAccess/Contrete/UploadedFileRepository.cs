using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
    public class UploadedFileRepository : GenericRepository<UploadedFile>, IUploadedFileRepository
    {
        public UploadedFileRepository(PortfoiloDbContext context) : base(context)
        {
        }

        // Sadece silinmemiş dosyaları getir (varsayılan davranış override)
        public override async Task<List<UploadedFile>> GetAllAsync()
        {
            return await _context.UploadedFiles
                .Where(x => !x.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public override async Task<UploadedFile?> GetByIdAsync(int id)
        {
            return await _context.UploadedFiles
                .Where(x => x.Id == id && !x.IsDeleted)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<List<UploadedFile>> GetAllActiveAsync()
        {
            return await _context.UploadedFiles
                .Where(x => !x.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<UploadedFile>> GetByProfileIdAsync(int profileId)
        {
            return await _context.UploadedFiles
                .Where(x => x.ProfileID == profileId && !x.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<UploadedFile>> GetByProfileIdWithDeletedAsync(int profileId)
        {
            return await _context.UploadedFiles
                .Where(x => x.ProfileID == profileId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<UploadedFile?> GetByIdIncludeDeletedAsync(int id)
        {
            return await _context.UploadedFiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var file = await _context.UploadedFiles.FirstOrDefaultAsync(x => x.Id == id);
            if (file == null) return;

            file.IsDeleted = true;
            file.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
