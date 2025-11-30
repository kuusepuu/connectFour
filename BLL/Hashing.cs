using System.Security.Cryptography;
using System.Text;

namespace BLL;

public static class Hashing
{
    // Probably not neccessary to clone and all, but should be a safe bet for async
    public static string CustomComputeHash(GameConfiguration conf)
    {
        // Make a shallow clone manually
        var clone = new GameConfiguration();
        clone.CopyFrom(conf);
        clone.ClearHash();

        var options = new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };

        var json = System.Text.Json.JsonSerializer.Serialize(clone, options);

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes);
    }
}