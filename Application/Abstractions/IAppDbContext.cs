
using Microsoft.EntityFrameworkCore;
using NetSentiel.Domain.Entities;

namespace NetSentiel.Application.Abstractions;

/// <summary>
/// Application katmanının veritabanından beklediği sözleşme.
/// Gerçek uygulaması Infrastructure'daki AppDbContext'tedir.
/// </summary>
public interface IAppDbContext
{
    DbSet<Network> Networks { get; }
    DbSet<Agent> Agents { get; }
    DbSet<EnrollmentCode> EnrollmentCodes { get; }
    DbSet<Device> Devices { get; }
    DbSet<DevicePort> DevicePorts { get; }
    DbSet<Alert> Alerts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}