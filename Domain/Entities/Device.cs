namespace NetSentiel.Domain.Entities;

/// <summary>
/// Ağda görülen bir cihaz. Kimliği MAC adresidir (IP değişebilir).
/// Aynı ağda aynı MAC tek kayıt olmalı: (NetworkId, Mac) unique index.
/// </summary>
public class Device
{
    /// <summary>Kaç ardışık taramada görünmezse cihaz çevrimdışı sayılır.</summary>
    public const int OfflineAfterMissedScans = 3;

    public int Id { get; set; }
    public int NetworkId { get; set; }
    public Network Network { get; set; } = default!;

    /// <summary>Normalize edilmiş MAC: "AA:BB:CC:DD:EE:FF".</summary>
    public string Mac { get; set; } = default!;

    public string? LastIp { get; set; }
    public string? Hostname { get; set; }
    public string? Vendor { get; set; }

    /// <summary>Rastgele (özel Wi-Fi adresi) MAC mı? Telefonlarda sık görülür.</summary>
    public bool IsRandomizedMac { get; set; }

    /// <summary>Kullanıcının verdiği isim: "Babamın telefonu".</summary>
    public string? CustomName { get; set; }

    /// <summary>Kullanıcı "tanıyorum" dedi mi? Güvenilmeyen cihazlar dikkat çeker.</summary>
    public bool IsTrusted { get; set; }

    public bool IsOnline { get; set; }
    public int ConsecutiveMissedScans { get; set; }

    public DateTime FirstSeenAt { get; set; }
    public DateTime LastSeenAt { get; set; }

    public ICollection<DevicePort> Ports { get; set; } = new List<DevicePort>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    /// <summary>Taramada görüldü. Cihaz daha önce çevrimdışıydıysa true döner.</summary>
    public bool MarkSeen(string? ip, string? hostname, string? vendor, DateTime utcNow)
    {
        var wasOffline = !IsOnline;
        LastIp = ip ?? LastIp;
        Hostname = hostname ?? Hostname;
        Vendor = vendor ?? Vendor;
        LastSeenAt = utcNow;
        IsOnline = true;
        ConsecutiveMissedScans = 0;
        return wasOffline;
    }

    /// <summary>Taramada görülmedi. Cihaz bu çağrıyla çevrimdışına geçtiyse true döner.</summary>
    public bool MarkMissed()
    {
        ConsecutiveMissedScans++;
        if (IsOnline && ConsecutiveMissedScans >= OfflineAfterMissedScans)
        {
            IsOnline = false;
            return true;
        }
        return false;
    }

    /// <summary>Panelde gösterilecek isim: önce kullanıcı adı, sonra hostname, sonra MAC.</summary>
    public string DisplayName => CustomName ?? Hostname ?? Mac;
}