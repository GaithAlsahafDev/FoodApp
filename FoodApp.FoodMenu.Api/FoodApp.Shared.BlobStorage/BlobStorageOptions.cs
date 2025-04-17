using System;

namespace FoodApp.Shared.BlobStorage;

public class BlobStorageOptions
{
    public string? ConnectionString { get; set; }
    public string? DishesContainerName { get; set; }
    public string? ReceiptsContainerName { get; set; }
}

