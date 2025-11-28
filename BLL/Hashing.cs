using System.Security.Cryptography;
using System.Text;

namespace BLL;

public static class Hashing
{
    public static string ComputeHash(GameConfiguration conf)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(conf);
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(bytes);
    }
}