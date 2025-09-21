using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace MCP.Auth;

/// <summary>
/// Simple token validator for Eleven Labs secret key validation
/// </summary>
public static class TokenValidator
{
    /// <summary>
    /// Validates a provided token against the configured secret
    /// </summary>
    /// <param name="providedToken">The token to validate</param>
    /// <param name="configuration">Configuration to get the expected token</param>
    /// <returns>True if the token is valid, false otherwise</returns>
    public static bool ValidateToken(string? providedToken, IConfiguration configuration)
    {
        if (string.IsNullOrEmpty(providedToken))
            return false;

        var expectedToken = configuration["Auth:Token"];
        if (string.IsNullOrEmpty(expectedToken))
            return false;

        // Use timing-safe comparison to prevent timing attacks
        return CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(providedToken),
            System.Text.Encoding.UTF8.GetBytes(expectedToken)
        );
    }

    /// <summary>
    /// Extracts token from various HTTP request sources
    /// </summary>
    /// <param name="context">HTTP context</param>
    /// <returns>Token string or null if not found</returns>
    public static string? ExtractToken(Microsoft.AspNetCore.Http.HttpContext context)
    {
        return context.Request.Headers["X-Secret-Token"].FirstOrDefault() ??
               context.Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "") ??
               context.Request.Query["secretToken"].FirstOrDefault();
    }
} 