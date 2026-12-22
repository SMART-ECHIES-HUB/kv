using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace kv.Services
{
    public class KeyVaultService
    {
        private readonly SecretClient _client;

        public KeyVaultService(IConfiguration configuration)
        {
            var keyVaultUrl = configuration["KeyVault:URL"];
            //var tenantId = configuration["KeyVault:TenantId"];
            //var clientId = configuration["KeyVault:ClientId"];
            //var clientSecret = configuration["KeyVault:ClientSecret"];

            //var credential = new ClientSecretCredential(
            //                    tenantId,
            //                    clientId,
            //                    clientSecret
            //                );

            _client = new SecretClient(
                new Uri(keyVaultUrl!),
                new DefaultAzureCredential()
            );
        }

        public async Task<string> GetSecretAsync(string secretName)
        {
            KeyVaultSecret secret =
                await _client.GetSecretAsync(secretName);
            return secret.Value;
        }
    }
}
