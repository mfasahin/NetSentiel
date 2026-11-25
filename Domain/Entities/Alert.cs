using Domain.Enums;

namespace NetSentiel.Domain.Entities;

public class Alert
{
    public int Id { get; set; }
    public int NetworkId { get; set; }
    public Network Network { get; set; } = default!;

    /// <summary>Uyarı bir cihazla ilgili değilse null (ileride genel uyarılar için).</summary>
    public int? DeviceId { get; set; }
    public Device? Device { get; set; }

    public AlertType Type { get; set; }
    public AlertSeverity Severity { get; set; }
    public string Message { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }

    /// <summary>E-posta/Telegram ile bildirildiği an. Null ise henüz gönderilmedi.</summary>
    public DateTime? NotifiedAt { get; set; }
}
