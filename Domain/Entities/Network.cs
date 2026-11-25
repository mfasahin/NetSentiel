namespace NetSentiel.Domain.Entities;

/// <summary>
/// Bir kullanıcının izlediği tek bir ev ağı. Multi-tenant yapının kökü:
/// diğer tüm veriler bu ağa, ağ da bir kullanıcıya bağlıdır.
/// </summary>
public class Network
{
    public int Id { get; set; }

    /// <summary>Identity kullanıcısının Id'si (IdentityUser.Id string'tir). Domain, Identity'yi bilmez.</summary>
    public string UserId { get; set; } = default!;

    public string Name { get; set; } = default!;      // "Evim", "Yazlık"
    public string? Subnet { get; set; }               // "192.168.1.0/24" (agent bildirir)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Agent> Agents { get; set; } = new List<Agent>();
    public ICollection<Device> Devices { get; set; } = new List<Device>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    public ICollection<EnrollmentCode> EnrollmentCodes { get; set; } = new List<EnrollmentCode>();
}