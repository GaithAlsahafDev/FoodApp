using FoodApp.OrderProcessing.Persistence.Contracts;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace FoodApp.OrderProcessing.Persistence;

public interface IOrderCosmosRepository
{
    Task<OrderQuoteStorageContract> CreateAsync(OrderQuoteStorageContract quote);
    Task<OrderQuoteStorageContract?> GetAsync(string id);
    Task MoveToPaidContainerAsync(OrderQuoteStorageContract quote);
}

public class OrderCosmosRepository(IOptions<CosmosDbOptions> options) : IOrderCosmosRepository
{
    //================================================================================================================
    public async Task<OrderQuoteStorageContract> CreateAsync(OrderQuoteStorageContract quote)
    {
        try
        {
            Container? container = GetTemporaryOrdersContainer();
            var response = await container.CreateItemAsync(quote, new PartitionKey(quote.id));
            return response.Resource;
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Failed to create quote in temporary container. Reason: {ex.Message}", ex);
        }
    }
    //================================================================================================================
    public async Task<OrderQuoteStorageContract?> GetAsync(string id)
    {
        try
        {
            Container container = GetTemporaryOrdersContainer();
            var response = await container.ReadItemAsync<OrderQuoteStorageContract>(
                id: id,
                partitionKey: new PartitionKey(id)
            );
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null; // عنصر مو موجود، نرجع null بهدوء
        }
    }

    //================================================================================================================
    public async Task MoveToPaidContainerAsync(OrderQuoteStorageContract quote)
    {
        try
        {
            Container? paidContainer = GetPaidOrdersContainer();
            await paidContainer.CreateItemAsync(quote, new PartitionKey(quote.id));

            Container? tempContainer = GetTemporaryOrdersContainer();
            await tempContainer.DeleteItemAsync<OrderQuoteStorageContract>(quote.id, new PartitionKey(quote.id));
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Failed to move quote {quote.id} to paid container. Reason: {ex.Message}", ex);
        }
    }
    //================================================================================================================
    // تحديد الكونتينر المؤقت
    private Container GetTemporaryOrdersContainer()
    {
        try
        {
            CosmosClient? client = new CosmosClient(options.Value.ConnectionString);
            Container? container = client
                .GetDatabase(options.Value.DatabaseName)
                .GetContainer(options.Value.TemporaryOrdersContainerName);

            return container;
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Failed to get temporary orders container. Reason: {ex.Message}", ex);
        }
    }
    //================================================================================================================
    // تحديد الكونتينر الدائم
    private Container GetPaidOrdersContainer()
    {
        try
        {
            CosmosClient? client = new CosmosClient(options.Value.ConnectionString);
            Container? container = client
                .GetDatabase(options.Value.DatabaseName)
                .GetContainer(options.Value.PaidOrdersContainerName);
            return container;
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Failed to get paid orders container. Reason: {ex.Message}", ex);
        }
    }
    //================================================================================================================
}
