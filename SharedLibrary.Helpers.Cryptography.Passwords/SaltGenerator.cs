using System.Security.Cryptography;

namespace QuVian.SharedLibrary.Helpers.Cryptography.Passwords;

public class SaltGenerator : ISaltGenerator
{
    public byte[] Generate()
    {
        // Implement a method to generate a secure, random salt
        byte[] salt = new byte[16];
        RandomNumberGenerator.Fill(salt);
        return salt;
    }
}
