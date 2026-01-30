using Azure.Storage.Blobs;
using FoodApp.Shared.BlobStorage;
using Microsoft.Extensions.Options;

namespace FoodApp.OrderProcessing.Persistence;

public interface IInvoiceBlobRepository
{
    Task<string> UploadPdfAsync(string blobName, byte[] content);
}

public class InvoiceBlobRepository(IOptions<BlobStorageOptions> options) : IInvoiceBlobRepository
{
    public async Task<string> UploadPdfAsync(string blobName, byte[] content)
    {
        try
        {
            BlobContainerClient container = GetReceiptsContainer();

            using var stream = new MemoryStream(content);
            BlobClient blobClient = container.GetBlobClient(blobName);
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to upload PDF to Blob Storage. Reason: {ex.Message}", ex);
        }
    }

    private BlobContainerClient GetReceiptsContainer()
    {
        BlobServiceClient serviceClient = new BlobServiceClient(options.Value.ConnectionString);
        BlobContainerClient container = serviceClient.GetBlobContainerClient(options.Value.ReceiptsContainerName);

        if (container is null)
            throw new Exception("Could not obtain Azure Blob receipts container.");

        return container;
    }
}
