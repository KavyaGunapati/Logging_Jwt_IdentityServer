using Duende.IdentityServer.Models;

namespace LoggingFiles.Config
{
    public class Config
    {
        public static IEnumerable<Client> Clients => new List<Client> {
            new Client
            {
                ClientId="serviceclient",
                AllowedGrantTypes=GrantTypes.ClientCredentials,
                //ClientId="myclient",
               // AllowedGrantTypes=GrantTypes.ResourceOwnerPassword,// For username/password
                ClientSecrets={ new Secret("secret".Sha256()) },
                AllowedScopes={"api1","openid","profile"},
               // AllowOfflineAccess=true,// for refresh tokens

            }
        };
        public static IEnumerable<ApiScope> ApiScopes => new List<ApiScope> {
            new ApiScope ( "api1", "My Api" )
        };
        public static IEnumerable<IdentityResource> IdentityResources => new List<IdentityResource> {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile()
        };
                
    }
}
