using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Infrastructure.Services;

public class AccountNumberProtector : IAccountNumberProtector
{
    private const string CipherPrefix = "enc:v1:";
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private readonly byte[] _key;

    public AccountNumberProtector(IConfiguration configuration)
    {
        var secret = configuration["EncryptionSettings:AccountKey"]
            ?? configuration["JwtSettings:Secret"]
            ?? "TRAMS_SUPER_SECRET_JWT_SIGNING_KEY_2026_MIN_32_CHARS!";
        _key = SHA256.HashData(Encoding.UTF8.GetBytes(secret));
    }

    public string Encrypt(string plainAccountNo)
    {
        var plaintext = Encoding.UTF8.GetBytes(plainAccountNo.Trim());
        var payload = new byte[NonceSize + TagSize + plaintext.Length];

        var nonce = payload.AsSpan(0, NonceSize);
        var tag = payload.AsSpan(NonceSize, TagSize);
        var ciphertext = payload.AsSpan(NonceSize + TagSize);

        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(_key, TagSize);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);

        return $"{CipherPrefix}{Convert.ToBase64String(payload)}";
    }

    public string Mask(AccountNumber account)
    {
        string last4;
        if (account.Nonencrypted > 0)
        {
            last4 = (account.Nonencrypted % 10000).ToString("D4");
        }
        else if (!string.IsNullOrWhiteSpace(account.AccountNo)
                 && !account.AccountNo.StartsWith(CipherPrefix, StringComparison.Ordinal)
                 && account.AccountNo.All(char.IsDigit)
                 && account.AccountNo.Length >= 4)
        {
            last4 = account.AccountNo[^4..];
        }
        else
        {
            last4 = account.Nonencrypted.ToString("D4");
        }

        return $"********{last4}";
    }
}
