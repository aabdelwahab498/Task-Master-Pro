namespace TaskManagerAPI.Models;

/// <summary>
/// A long-lived opaque token used to obtain new access tokens without re-authentication.
/// Tokens are rotated on every use — each refresh revokes the old token and issues a new one.
/// The <see cref="ReplacedByToken"/> field creates an audit chain across rotations.
/// </summary>
public class RefreshToken
{
    public int Id { get; set; }

    /// <summary>Cryptographically secure random value (URL-safe Base64, 88 chars).</summary>
    public string Token { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    /// <summary>Token is valid until this UTC timestamp (default: 30 days after creation).</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Set when the token is explicitly revoked (logout) or rotated (refresh).</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>IP address that created this token — stored for audit purposes.</summary>
    public string? CreatedByIp { get; set; }

    /// <summary>IP address that triggered revocation — stored for audit purposes.</summary>
    public string? RevokedByIp { get; set; }

    /// <summary>
    /// The token value that replaced this one during rotation.
    /// Forms an audit chain: follow this field to trace the full token lifecycle.
    /// </summary>
    public string? ReplacedByToken { get; set; }

    // ── FK → AppUser ─────────────────────────────────────────────────────────
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;

    // ── Computed helpers (not persisted) ─────────────────────────────────────

    /// <summary>True if the token's expiry has passed.</summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>True if the token has been explicitly revoked.</summary>
    public bool IsRevoked => RevokedAt.HasValue;

    /// <summary>True only if the token is neither expired nor revoked.</summary>
    public bool IsActive => !IsRevoked && !IsExpired;
}
