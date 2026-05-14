using System.Security.Cryptography;
using System.Text;
using WebStore.Application.DTOs;
using WebStore.Application.Interfaces;

namespace WebStore.Application.Services;

internal static class PasswordHelper
{
    public static string Hash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password is required.", nameof(password));

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static bool Matches(string password, string passwordHash) =>
        string.Equals(Hash(password), passwordHash, StringComparison.OrdinalIgnoreCase);
}

internal static class SessionTokenStore
{
    private static readonly Dictionary<string, int> CustomerTokens = new();
    private static readonly Dictionary<string, int> AdminTokens = new();
    private static readonly object Lock = new();

    public static string CreateCustomerToken(int customerId) => CreateToken(CustomerTokens, customerId, "customer");
    public static string CreateAdminToken(int adminId) => CreateToken(AdminTokens, adminId, "admin");

    public static void RemoveCustomerToken(string token) => RemoveToken(CustomerTokens, token);
    public static void RemoveAdminToken(string token) => RemoveToken(AdminTokens, token);

    private static string CreateToken(Dictionary<string, int> store, int userId, string prefix)
    {
        var rawToken = $"{prefix}:{userId}:{Guid.NewGuid():N}";
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(rawToken));

        lock (Lock)
        {
            store[token] = userId;
        }

        return token;
    }

    private static void RemoveToken(Dictionary<string, int> store, string token)
    {
        lock (Lock)
        {
            store.Remove(token);
        }
    }
}

internal static class ServiceRules
{
    public const string Created = "Created";
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Shipped = "Shipped";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static void EnsurePositive(int value, string name)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(name, $"{name} must be greater than zero.");
    }

    public static void EnsureMoney(decimal value, string name)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(name, $"{name} cannot be negative.");
    }

    public static void SetActive(IDisable entity, bool isActive)
    {
        entity.Activity ??= new ActivityInfo();
        entity.Activity.IsActive = isActive;
        entity.Activity.UpdateDate = DateTime.UtcNow;
    }

    public static bool IsActive(IDisable entity) => entity.Activity == null || entity.Activity.IsActive;
}
