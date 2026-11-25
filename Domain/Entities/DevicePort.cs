using Domain.Enums;

namespace NetSentiel.Domain.Entities;

/// <summary>
/// Bir cihazdaki portun mevcut durumu. Her tarama için yeni satır eklemek yerine
/// tek satır tutulur: (DeviceId, Port) unique. Geçmiş, FirstSeenAt ile anlaşılır.
/// </summary>
public class DevicePort
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public int Port { get; set; }
    public string Service { get; set; } = "unknown";
    public PortRisk Risk { get; set; } = PortRisk.Low;
    public string? Note { get; set; }

    /// <summary>Son taramada açık mıydı? Kapanan port silinmez, false yapılır.</summary>
    public bool IsOpen { get; set; } = true;

    public DateTime FirstSeenAt { get; set; }
    public DateTime LastSeenAt { get; set; }
}