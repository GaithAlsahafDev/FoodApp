using System;

namespace FoodApp.OrderProcessing.Persistence;

public class CosmosDbOptions
{
    public string? ConnectionString { get; set; }
    public string? DatabaseName { get; set; }
    public string? TemporaryOrdersContainerName { get; set; }
    public string? PaidOrdersContainerName { get; set; }
}
