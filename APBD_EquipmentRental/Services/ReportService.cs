using APBD_EquipmentRental.Domain.Equipment;
using APBD_EquipmentRental.Domain.Rentals;

namespace APBD_EquipmentRental.Services;

public class ReportService
{
    private readonly List<Rental> _rentals;
    private readonly List<Device> _devices;

    public ReportService(List<Rental> rentals, List<Device> devices)
    {
        _rentals = rentals;
        _devices = devices;
    }

    public void PrintAllEquipment()
    {
        Console.WriteLine("\n-------LISTA CAŁEGO SPRZĘTU---------");
        foreach (var device in _devices)
        {
            Console.WriteLine(device.ToString()); 
        }
    }

    public void PrintAvailableEquipment()
    {
        Console.WriteLine("\n-------DOSTĘPNY SPRZĘT--------");
        var available = _devices.Where(d => d.Status == EquipmentStatus.Available).ToList();
        if (available.Count == 0) 
            Console.WriteLine("Obecnie brak dostępnego sprzętu.");
            
        foreach (var device in available)
        {
            Console.WriteLine(device.ToString());
        }
    }
    public void PrintActiveRentals(Guid userId)
    {
        var activeRentals = _rentals.Where(r => r.User.Id == userId && r.IsActive).ToList();
        
        Console.WriteLine("\n-------Aktywne wypożyczenia-----------");
        if (activeRentals.Count == 0) 
        {
            Console.WriteLine("Brak aktywnych wypożyczeń.");
        }

        foreach (var rental in activeRentals)
        {
            Console.WriteLine($"- {rental.Device.Name} {rental.Device.Model} (Do zwrotu: {rental.DueDate:yyyy-MM-dd})");
        }
    }

    public void PrintOverdueRentals(DateTime currentDate)
    {
        var overdueRentals = _rentals.Where(r => r.IsOverdue(currentDate)).ToList();
    
        Console.WriteLine("\n---------Przeterminowane wypożyczenia----------");
        if (overdueRentals.Count == 0) 
        {
            Console.WriteLine("Brak przeterminowanych wypożyczeń.");
            return;
        }

        foreach (var rental in overdueRentals)
        {
            Console.WriteLine($"- {rental.User.FullName} spóźnia się ze zwrotem {rental.Device.Name} {rental.Device.Model} (Termin minął: {rental.DueDate:yyyy-MM-dd})");
        }
    }
    
    
    public void PrintSystemSummary()
    {
        var allDevices = _devices;
        int available = allDevices.Count(e => e.Status == EquipmentStatus.Available);
        int rented = allDevices.Count(e => e.Status == EquipmentStatus.Rented);
        int unavailable = allDevices.Count(e => e.Status == EquipmentStatus.InMaintenance);
        
        Console.WriteLine("\n-------RAPORT STANU WYPOŻYCZALNI---------");
        Console.WriteLine($"Całkowita liczba sprzętu: {allDevices.Count}");
        Console.WriteLine($"- Dostępne: {available}");
        Console.WriteLine($"- Wypożyczone: {rented}");
        Console.WriteLine($"- W serwisie: {unavailable}");
    }
}