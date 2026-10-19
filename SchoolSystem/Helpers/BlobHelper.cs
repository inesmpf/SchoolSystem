using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Http;

namespace SchoolSystem.Helpers
{
    public class BlobHelper : IBlobHelper
    {
        private readonly BlobServiceClient _blobServiceClient;


        public BlobHelper(IConfiguration configuration)
        {
            string connectionString = configuration["Blob:ConnectionString"];

            if (connectionString == null)
            {
                throw new InvalidOperationException("Blob connection string not configured.");
            }

            _blobServiceClient = new BlobServiceClient(connectionString);
        }


        public async Task<Guid> UploadBlobAsync(IFormFile file, string containerName)
        {
            Guid name = Guid.NewGuid();

            BlobContainerClient container = _blobServiceClient.GetBlobContainerClient(containerName);

            BlobClient blob = container.GetBlobClient(name.ToString());

            using Stream stream = file.OpenReadStream();

            await blob.UploadAsync(stream, new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = file.ContentType
                    }
                });

            return name;
        }


        public string GetBlobSasUrl(Guid blobId, string containerName)
        {
            BlobContainerClient container = _blobServiceClient.GetBlobContainerClient(containerName);

            BlobClient blob = container.GetBlobClient(blobId.ToString());

            BlobSasBuilder sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = containerName,
                BlobName = blobId.ToString(),
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            return blob.GenerateSasUri(sasBuilder).ToString();
        }


        public async Task DeleteBlobAsync(Guid blobId, string containerName)
        {
            BlobContainerClient container = _blobServiceClient.GetBlobContainerClient(containerName);

            BlobClient blob = container.GetBlobClient(blobId.ToString());

            await blob.DeleteIfExistsAsync();
        }
    }
}