using System.Security.Cryptography;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.IdentityContext.ValueObjects;

public class Password : ValueObject
{
    private const string Valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
    private const string Special = "!@#$%ˆ&*(){}[];";

    protected Password()
    {
    }

    public Password(string? text = null)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(text))
            text = Generate();

        Hash = Hashing(text);
    }

    public string Hash { get; } = string.Empty;
    public string ResetCode { get; private set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();

    public bool Challenge(string plainTextPassword)
    {
        return Verify(Hash, plainTextPassword);
    }

    public void RegenerateResetCode()
    {
        ResetCode = Guid.NewGuid().ToString("N")[..8].ToUpper();
    }

    private static string Generate(
        short length = 16,
        bool includeSpecialChars = true,
        bool upperCase = false)
    {
        var chars = includeSpecialChars ? Valid + Special : Valid;
        var startRandom = upperCase ? 26 : 0;
        var index = 0;
        var res = new char[length];
        var rnd = new Random();

        while (index < length)
            res[index++] = chars[rnd.Next(startRandom, chars.Length)];

        return new string(res);
    }

    private static string Hashing(
        string password,
        short saltSize = 16,
        short keySize = 32,
        int iterations = 10000,
        char splitChar = '.')
    {
        if (string.IsNullOrEmpty(password))
            throw new Exception("Password should not be null or empty");
        //TODO: Ativar o saltKey do Configuration.Secrets.PasswordSaltKey
        //password += Configuration.Secrets.PasswordSaltKey;

        var salt = RandomNumberGenerator.GetBytes(saltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            keySize);

        var saltBase64 = Convert.ToBase64String(salt);
        var keyBase64 = Convert.ToBase64String(key);

        return $"{iterations}{splitChar}{saltBase64}{splitChar}{keyBase64}";
    }

    private static bool Verify(
        string hash,
        string password,
        short keySize = 32,
        int iterations = 10000,
        char splitChar = '.')
    {
        //TODO Ativar o saltKey do Configuration.Secrets.PasswordSaltKey
        // password += Configuration.Secrets.PasswordSaltKey;

        var parts = hash.Split(splitChar, 3);
        if (parts.Length != 3)
            return false;

        var hashIterations = Convert.ToInt32(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var key = Convert.FromBase64String(parts[2]);

        if (hashIterations != iterations)
            return false;

        var keyToCheck = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            keySize);

        return keyToCheck.SequenceEqual(key);
    }
}