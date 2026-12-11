using Azure.Security.KeyVault.Secrets;
using SaaSPos.Common.AzureKeyVault;

namespace Common.AzureKeyVault;

public class AzureKeyVaultSecretService : IKeyVaultSecretService
{
    private readonly SecretClient _secretClient;

    public AzureKeyVaultSecretService(SecretClient secretClient)
    {
        _secretClient = secretClient;
    }

    public async Task<string?> GetSecretAsync(
        string secretName,
        CancellationToken cancellationToken = default)
    {
        KeyVaultSecret secret =
            await _secretClient.GetSecretAsync(
                secretName,
                cancellationToken: cancellationToken);

        return secret.Value;
    }
}