using Duende.IdentityServer.Models;

namespace FoodApp.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            {
                new ApiScope(
                    name: "foodapp.foodmenu.api.read",
                    displayName: "FoodApp FoodMenu Api Read Access"),
                new ApiScope(
                    name: "foodapp.foodmenu.api.write",
                    displayName: "FoodApp FoodMenu Api Write Access")

            };

    public static IEnumerable<Client> Clients =>
        new Client[]
            { 
                new Client{
                    ClientId = "postman-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = { new Secret("foodAppPostman".Sha256())},
                    AllowedScopes = { "foodapp.foodmenu.api.read", "foodapp.foodmenu.api.write" }
                },
                new Client{
                    ClientId = "orderprocessing-api-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = { new Secret("foodAppOrderProcessing".Sha256())},
                    AllowedScopes = { "foodapp.foodmenu.api.read" }
                },
            };
}