namespace NetSentiel.Domain.Entities;

/// <summary>
/// Agent eşleştirmesi için tek kullanımlık, kısa ömürlü kod.
/// Kullanıcı panelde "Agent ekle" deyince üretilir.
/// </summary>
public class EnrollmentCode
{
    public int Id { get; set; }
    public int NetworkId { get; set; }
    public Network Network { get; set; } = default!;

    /// <summary>Kodun hash'i. Düz kod sadece kullanıcıya bir kez gösterilir.</summary>
    public string CodeHash { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    public bool IsValid(DateTime utcNow) => UsedAt == null && ExpiresAt > utcNow;
}