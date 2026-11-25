namespace NetSentiel.Domain.Entities;

/// <summary>
/// Kullanıcının ağında çalışan agent kurulumu. Sunucuya kendini token ile tanıtır.
/// </summary>
public class Agent
{
    public int Id { get; set; }
    public int NetworkId { get; set; }
    public Network Network { get; set; } = default!;

    public string Name { get; set; } = "Agent";      // "Raspberry Pi", "Salon PC"

    /// <summary>Token'ın SHA-256 hash'i. Düz token ASLA saklanmaz.</summary>
    public string TokenHash { get; set; } = default!;

    public string? Version { get; set; }              // Agent sürümü
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastSeenAt { get; set; }         // Son başarılı veri gönderimi

    /// <summary>İptal edilen agent'ın token'ı artık kabul edilmez.</summary>
    public bool IsRevoked { get; set; }
}