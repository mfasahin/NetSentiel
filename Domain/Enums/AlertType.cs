namespace Domain.Enums;

public enum AlertType
{
    NewDevice = 1,        // Ağda daha önce görülmemiş MAC belirdi
    RiskyPortOpened = 2,  // Bir cihazda yeni riskli port açıldı
    DeviceOffline = 3,    // Güvenilir cihaz uzun süredir görünmüyor
    DeviceBackOnline = 4  // Çevrimdışı cihaz geri geldi
}