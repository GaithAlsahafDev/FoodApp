using System.Net.Http.Json;
using Duende.IdentityModel.Client;
using FoodApp.FoodMenu.Api.Contracts;
using Microsoft.Extensions.Configuration;

namespace FoodApp.OrderProcessing.Service;

public interface IMenuApiClient
{
    Task<DishResponseContract?> GetDishByIdAsync(int dishId);
}

public class MenuApiClient(IHttpClientFactory httpClient, IConfiguration config) : IMenuApiClient
{
    private readonly string _baseUrl = config["FoodMenuApiHost"]
        ?? throw new Exception("Missing FoodMenuApiHost");

    public async Task<DishResponseContract?> GetDishByIdAsync(int dishId)
    {
        var authority = config.GetValue<string>("IdentityServerHost") ?? throw new Exception("Authority not configured.");
        var client = httpClient.CreateClient();
        var disco = await client.GetDiscoveryDocumentAsync(authority);
        var tokenResponse = await client.RequestClientCredentialsTokenAsync(
        new ClientCredentialsTokenRequest
        {
            Address = disco.TokenEndpoint,
            ClientId = config["Identity:ClientId"] ?? throw new Exception("ClientId not configured."),
            ClientSecret = config["Identity:ClientSecret"] ?? throw new Exception("ClientSecret not configured."),
            Scope = config["Identity:Scope"] ?? throw new Exception("Scope not configured.")

        }
);
        client.SetBearerToken(tokenResponse.AccessToken!);
        string? url = $"{_baseUrl}/api/dishes/{dishId}";
        return await client.GetFromJsonAsync<DishResponseContract>(url);
    }
}
