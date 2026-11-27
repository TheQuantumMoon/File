using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace HWT.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
              new IdentityResource( 
            name: "roles",
            userClaims: new[] { JwtClaimTypes.Role }
        )
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("HWT.Scope.API", [JwtClaimTypes.Role]),
            new ApiScope("HWT.Scope.m2m"),
            new ApiScope(IdentityServerConstants.LocalApi.ScopeName, [JwtClaimTypes.Role])
        };

    public static IEnumerable<Client> Clients(IConfiguration config) =>
        new Client[]
        {
            // m2m client credentials flow client
            new Client
            {
                ClientId = "m2m.client",
                ClientName = "Client Credentials Client",

                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = { new Secret(config["m2mSecret"].Sha256()) },

                AllowedScopes = { "HWT.Scope.m2m" }
            },

            new Client{
                ClientId = "postman-client",
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = {
                    new Secret(config["PostmanSecret"].Sha256())
                },
                AllowedScopes = { "HWT.Scope.API","HWT.Scope.m2m" }
            },

                      new Client {
                ClientId = "webapp-client",
                ClientSecrets = {new Secret("webapp-secret".Sha256())},
                AllowedGrantTypes = GrantTypes.Code,
                AllowedScopes = {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.LocalApi.ScopeName,
                    "HWT.Scope.API",
                    "roles"
                },
                
          RedirectUris = ["http://localhost:5173/"],

PostLogoutRedirectUris = ["http://localhost:5173/"],

AllowedCorsOrigins = ["http://localhost:5173"],
              
            }

        };

}
