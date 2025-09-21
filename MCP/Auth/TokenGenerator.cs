using System.Security.Cryptography;

namespace MCP.Auth;

/// <summary>
/// Simple token generator for creating secure tokens
/// </summary>
public static class TokenGenerator
{
    /// <summary>
    /// Generates a cryptographically secure token
    /// </summary>
    /// <returns>A base64-encoded secure token</returns>
    public static string GenerateSecretToken()
    {
        using var rng = RandomNumberGenerator.Create();
        byte[] tokenBytes = new byte[32]; // 256 bits
        rng.GetBytes(tokenBytes);
        return Convert.ToBase64String(tokenBytes);
    }
} 