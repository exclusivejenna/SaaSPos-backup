namespace SaaSPos.Common.AzureKeyVault;

public interface IKeyVaultSecretService
{
    Task<string?> GetSecretAsync(
        string secretName,
        CancellationToken cancellationToken = default);
}