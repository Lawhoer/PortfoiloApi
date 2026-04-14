using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
    public interface IUploadedFileService
    {
        Task<List<UploadedFileDTO>> GetAllAsync();
        Task<UploadedFileDTO> GetByIdAsync(int id);
        Task<List<UploadedFileDTO>> GetByProfileIdAsync(int profileId);
        Task<List<UploadedFileDTO>> GetByProfileIdWithDeletedAsync(int profileId);
        Task<UploadedFileDTO> UploadAsync(int profileId, Stream fileStream, string originalFileName, long fileSize, string webRootPath);
        Task SoftDeleteAsync(int id);
        Task DeleteAsync(int id, string webRootPath);
    }
}
