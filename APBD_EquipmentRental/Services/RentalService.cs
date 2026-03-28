using APBD_EquipmentRental.Domain.Equipment;
using APBD_EquipmentRental.Domain.Rentals;
using APBD_EquipmentRental.Domain.Users;
using APBD_EquipmentRental.Exceptions;

namespace APBD_EquipmentRental.Services;

public class RentalService
{
    private readonly List<User> _users;
    private readonly List<Device> _devices;
    private readonly List<Rental> _rentals;
    private readonly IPenaltyCalculator _penaltyCalculator;

    public RentalService(
        List<User> users, 
        List<Device> devices, 
        List<Rental> rentals,
        IPenaltyCalculator penaltyCalculator)
    {
        _users = users;
        _devices = devices;
        _rentals = rentals;
        _penaltyCalculator = penaltyCalculator;
    }

    public Rental RentDevice(Guid userId, Guid deviceId, DateTime rentDate, int days)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        if (user == null) throw new DomainException("Nie znaleziono użytkownika.");

        var device = _devices.FirstOrDefault(d => d.Id == deviceId);
        if (device == null) throw new DomainException("Nie znaleziono sprzętu.");

        if (device.Status != EquipmentStatus.Available)
        {
            throw new DeviceUnavailableException();
        }

        int activeRentalsCount = _rentals.Count(r => r.User.Id == userId && r.IsActive);
        
        if (activeRentalsCount >= user.MaxActiveRentals)
        {
            throw new RentalLimitExceededException();
        }

        var dueDate = rentDate.AddDays(days);
        var rental = new Rental(user, device, rentDate, dueDate);
        
        device.Status = EquipmentStatus.Rented;
        _rentals.Add(rental);

        return rental;
    }

    public void ReturnDevice(Guid rentalId, DateTime returnDate)
    {
        var rental = _rentals.FirstOrDefault(r => r.Id == rentalId);
        if (rental == null) throw new DomainException("Nie znaleziono wypożyczenia.");
        
        if (!rental.IsActive)
        {
            throw new DomainException("To wypożyczenie zostało już zakończone.");
        }

        decimal penalty = _penaltyCalculator.CalculatePenalty(rental, returnDate);
        rental.MarkAsReturned(returnDate, penalty);
        rental.Device.Status = EquipmentStatus.Available;
    }

    public void MarkDeviceAsInMaintenance(Guid deviceId)
    {
        var device = _devices.FirstOrDefault(d => d.Id == deviceId);
        if (device == null) throw new DomainException("Nie znaleziono sprzętu.");

        if (device.Status == EquipmentStatus.Rented)
        {
            throw new DomainException("Sprzęt jest wypożyczony. Nie można wysłać do naprawy.");
        }
        
        device.Status = EquipmentStatus.InMaintenance;
    }
}