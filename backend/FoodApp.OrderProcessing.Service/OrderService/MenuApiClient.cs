using System.Net.Http.Json;
using FoodApp.FoodMenu.Api.Contracts;
using Microsoft.Extensions.Configuration;

namespace FoodApp.OrderProcessing.Service;

public interface IMenuApiClient
{
    Task<DishResponseContract?> GetDishByIdAsync(int dishId);
}

public class MenuApiClient(IHttpClientFactory httpClient, IConfiguration config) : IMenuApiClient
{
    public async Task<DishResponseContract?> GetDishByIdAsync(int dishId)
    {
        string baseUrl = config["FoodMenuApiHost"] ?? throw new Exception("Missing FoodMenuApiHost");
        var client = httpClient.CreateClient();
        string? url = $"{baseUrl}/api/dishes/{dishId}";
        return await client.GetFromJsonAsync<DishResponseContract>(url);
    }
}
