using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace FoodApp.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResource("roles", "User roles", new[] { "role" })
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            {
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
                    AllowedScopes = { "foodapp.foodmenu.api.write" }
                },
                new Client
                {
                    ClientId = "react-frontend-client",
                    ClientName = "React Frontend Client",
                    AllowedGrantTypes = GrantTypes.Code,
                    RequirePkce = true,
                    RequireClientSecret = false,

                    RedirectUris = { "http://localhost:5173/callback" },
                    PostLogoutRedirectUris = { "http://localhost:5173/" },
                    AllowedCorsOrigins = { "http://localhost:5173" },

                    AllowedScopes = {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles",
                        "foodapp.foodmenu.api.write"
                    },

                    AllowAccessTokensViaBrowser = true,
                    AlwaysIncludeUserClaimsInIdToken = true
                }
            };
}