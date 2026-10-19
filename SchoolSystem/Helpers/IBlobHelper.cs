using Microsoft.AspNetCore.Http;

namespace SchoolSystem.Helpers
{
    public interface IBlobHelper
    {
        Task<Guid> UploadBlobAsync(IFormFile file, string containerName);

        string GetBlobSasUrl(Guid blobId, string containerName);

        Task DeleteBlobAsync(Guid blobId, string containerName);
    }
}