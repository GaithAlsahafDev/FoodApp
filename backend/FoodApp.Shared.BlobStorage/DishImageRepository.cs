using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FoodApp.Shared.BlobStorage;

public interface IDishImageBlobRepository
{
    Task<string> UploadImageAsync(IFormFile file, string dishName);
    Task DeleteImageAsync(string imageUrl);
}

public class DishImageBlobRepository(IOptions<BlobStorageOptions> options) : IDishImageBlobRepository
{
    //================================================================================================
    public async Task<string> UploadImageAsync(IFormFile file, string dishName)
    {
        BlobContainerClient? container = GetDishesContainer();

        string? safeName = dishName.Replace(" ", "-");
        string? blobName = $"{safeName}-{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        BlobClient? blobClient = container.GetBlobClient(blobName);
        using Stream? stream = file.OpenReadStream();

        await blobClient.UploadAsync(stream, overwrite: true);

        return blobClient.Uri.ToString();
    }
    //================================================================================================
    public async Task DeleteImageAsync(string imageUrl)
    {
        BlobContainerClient? container = GetDishesContainer();

        string? blobName = Path.GetFileName(new Uri(imageUrl).AbsolutePath);
        BlobClient? blobClient = container.GetBlobClient(blobName);

        await blobClient.DeleteIfExistsAsync();
    }
    //================================================================================================
    private BlobContainerClient GetDishesContainer()
    {
        BlobServiceClient? serviceClient = new BlobServiceClient(options.Value.ConnectionString);
        BlobContainerClient? container = serviceClient.GetBlobContainerClient(options.Value.DishesContainerName);

        if (container is null)
            throw new Exception("Could not obtain Azure Blob dishes container.");

        return container;
    }
    //================================================================================================
}
