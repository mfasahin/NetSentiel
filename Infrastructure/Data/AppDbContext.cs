using NetSentiel.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NetSentiel.Application.Abstractions;

namespace NetSentiel.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Network> Networks => Set<Network>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<EnrollmentCode> EnrollmentCodes => Set<EnrollmentCode>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DevicePort> DevicePorts => Set<DevicePort>();
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Identity tabloları için ŞART, silme

        builder.Entity<Network>(e =>
        {
            e.Property(x => x.UserId).HasMaxLength(450).IsRequired(); // AspNetUsers.Id ile aynı uzunluk
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Subnet).HasMaxLength(50);
            e.HasIndex(x => x.UserId);

            // Kullanıcı silinirse ağları da silinir
            e.HasOne<IdentityUser>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Agent>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.TokenHash).HasMaxLength(64).IsRequired(); // SHA-256 hex = 64 karakter
            e.Property(x => x.Version).HasMaxLength(30);
            e.HasIndex(x => x.TokenHash).IsUnique(); // token ile agent bulunacak, hızlı ve benzersiz olmalı

            e.HasOne(x => x.Network).WithMany(n => n.Agents)
                .HasForeignKey(x => x.NetworkId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<EnrollmentCode>(e =>
        {
            e.Property(x => x.CodeHash).HasMaxLength(64).IsRequired();
            e.HasIndex(x => x.CodeHash);

            e.HasOne(x => x.Network).WithMany(n => n.EnrollmentCodes)
                .HasForeignKey(x => x.NetworkId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Device>(e =>
        {
            e.Property(x => x.Mac).HasMaxLength(17).IsRequired(); // "AA:BB:CC:DD:EE:FF"
            e.Property(x => x.LastIp).HasMaxLength(45);
            e.Property(x => x.Hostname).HasMaxLength(255);
            e.Property(x => x.Vendor).HasMaxLength(200);
            e.Property(x => x.CustomName).HasMaxLength(100);
            e.Ignore(x => x.DisplayName); // hesaplanan alan, tabloya yazılmaz

            // Aynı ağda aynı MAC iki kez olamaz
            e.HasIndex(x => new { x.NetworkId, x.Mac }).IsUnique();

            e.HasOne(x => x.Network).WithMany(n => n.Devices)
                .HasForeignKey(x => x.NetworkId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DevicePort>(e =>
        {
            e.Property(x => x.Service).HasMaxLength(50).IsRequired();
            e.Property(x => x.Note).HasMaxLength(200);
            e.Property(x => x.Risk).HasConversion<string>().HasMaxLength(20); // veritabanında "High" gibi okunur

            // Bir cihazda aynı port tek satır
            e.HasIndex(x => new { x.DeviceId, x.Port }).IsUnique();

            e.HasOne(x => x.Device).WithMany(d => d.Ports)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Alert>(e =>
        {
            e.Property(x => x.Message).HasMaxLength(500).IsRequired();
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Severity).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => new { x.NetworkId, x.CreatedAt });

            e.HasOne(x => x.Network).WithMany(n => n.Alerts)
                .HasForeignKey(x => x.NetworkId)
                .OnDelete(DeleteBehavior.Cascade);

            // DİKKAT: Burası Cascade OLAMAZ. Network -> Device -> Alert ve Network -> Alert
            // iki ayrı silme yolu oluşturur; SQL Server "multiple cascade paths" hatası verir.
            e.HasOne(x => x.Device).WithMany(d => d.Alerts)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}