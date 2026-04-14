using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Abstract
{
    public interface IUploadedFileRepository : IGenericRepository<UploadedFile>
    {
        Task<List<UploadedFile>> GetByProfileIdAsync(int profileId);
        Task<List<UploadedFile>> GetByProfileIdWithDeletedAsync(int profileId);
        Task<List<UploadedFile>> GetAllActiveAsync();
        Task<UploadedFile?> GetByIdIncludeDeletedAsync(int id);
        Task SoftDeleteAsync(int id);
    }
}
