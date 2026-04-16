using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace VShop.IdentityServer.Configuration
{
    public class IdentityConfiguration
    {
        public const string Admin = "Admin";
        public const string Client = "Client";

        public static IEnumerable<IdentityResource> IdentityResources =>
            new List<IdentityResource>
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResources.Email()
            };

        public static IEnumerable<ApiScope> ApiScopes =>
            new List<ApiScope>
            {
                new ApiScope("vshop", "VShop Server"),
                new ApiScope("read", "Read data"),
                new ApiScope("write", "Write data"),
                new ApiScope("delete", "Delete data")
            };

        public static IEnumerable<Client> Clients =>
            new List<Client>
            {
                // Machine-to-machine client
                new Client
                {
                    ClientId = "client",
                    ClientSecrets = { new Secret("richard$Stela".Sha256()) },
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    AllowedScopes = { "read", "write", "delete" }
                },

                // Web application (VShop)
                new Client
                {
                    ClientId = "vshop",
                    ClientSecrets = { new Secret("stela$richard".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,

                    RedirectUris = { "https://localhost:7165/signin-oidc" },
                    PostLogoutRedirectUris = { "https://localhost:7165/signout-callback-oidc" },

                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
                        "vshop"
                    }
                }
            };
    }
}
