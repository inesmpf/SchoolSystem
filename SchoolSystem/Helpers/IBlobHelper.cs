using Microsoft.AspNetCore.Http;

namespace SchoolSystem.Helpers
{
    public interface IBlobHelper
    {
        /// <summary>
        /// Uploads a file to Azure Blob Storage
        /// </summary>
        /// <param name="file">File to upload</param>
        /// <param name="containerName">Blob container name</param>
        /// <returns>The ID of the uploaded blob</returns>
        Task<Guid> UploadBlobAsync(IFormFile file, string containerName);

        /// <summary>
        /// Gets the URL for a stored blob
        /// </summary>
        /// <param name="blobId">Blob ID</param>
        /// <param name="containerName">Blob container name</param>
        /// <returns>The blob URL</returns>
        string GetBlobSasUrl(Guid blobId, string containerName);

        /// <summary>
        /// Deletes a blob from Azure Blob Storage
        /// </summary>
        /// <param name="blobId">Blob ID</param>
        /// <param name="containerName">Blob container name</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task DeleteBlobAsync(Guid blobId, string containerName);
    }
}