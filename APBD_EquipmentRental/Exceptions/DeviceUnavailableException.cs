namespace APBD_EquipmentRental.Exceptions;

public class DeviceUnavailableException : DomainException
{
    public DeviceUnavailableException() : base("Urządzenie jest niedostępne.") { } 
}
