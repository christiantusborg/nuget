using System.Security.Cryptography;

namespace QuVian.SharedLibrary.Extensions.Strings.Cryptography.Interfaces;

public interface ICryptographyKeyVault
{
    Task CreateAsymmetricAsync(string publicKey);
    Task CreateSymmetricAsync(string publicKey);
    Task<RSA> LoadAsymmetricAsync(string keyName, KeyType keyType);
}