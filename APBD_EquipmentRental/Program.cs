using APBD_EquipmentRental.Domain.Equipment;
using APBD_EquipmentRental.Domain.Rentals;
using APBD_EquipmentRental.Domain.Users;
using APBD_EquipmentRental.Exceptions;
using APBD_EquipmentRental.Services;

namespace APBD_EquipmentRental;

class Program
{
    static void Main(string[] args)
    {
        var users = new List<User>();
        var devices = new List<Device>();
        var rentals = new List<Rental>();
        
        var penaltyCalculator = new StandardPenaltyCalculator(17.0m);
        
        var rentalService = new RentalService(users, devices, rentals, penaltyCalculator);
        var reportService = new ReportService(rentals, devices);

        var laptop1 = new Laptop("MSI", "Katana", 3000.0m, 17.0, 32, 512, true);
        var laptop2 = new Laptop("Acer", "Aspire", 2400.0m, 16.0, 16, 512, false);
        var projector1 = new Projector("Epson", "EB-FH08", 3200.0m, "Full HD", 3000, ProjectorLightSource.Lamp);
        var camera1 = new Camera("Sony", "A7", 11000.0m, true, "4K 60fps");
        
        
        devices.Add(laptop1);
        devices.Add(laptop2);
        devices.Add(projector1);
        devices.Add(camera1);

        var student1 = new Student("Jan", "Kowalski", "jan.kowalski@pjwstk.edu.pl", "123456789", "s12345");
        var employee1 = new Employee("Adam", "Kowalski", "adam.k@gmail.com", "999888777", "IT", "Programmer");
        
        users.Add(student1);
        users.Add(employee1);

        var today = DateTime.Today;

        Console.WriteLine("---------DEMO SYSTEMU WYPOŻYCZALNI---------------");

        reportService.PrintAllEquipment();
        reportService.PrintAvailableEquipment();

        try
        {
            Console.WriteLine("\nPróba poprawnego wypożyczenia...");
            rentalService.RentDevice(student1.Id, laptop1.Id, today, 7);
            Console.WriteLine($"{student1.FullName} wypożyczył {laptop1.Name} {laptop1.Model}.");
            
            rentalService.RentDevice(student1.Id, projector1.Id, today, 3);
            Console.WriteLine($"{student1.FullName} wypożyczył {projector1.Name} {projector1.Model}.");
        }
        catch (DomainException ex) 
        { 
            Console.WriteLine($"Błąd: {ex.Message}"); 
        }

        reportService.PrintAvailableEquipment();

        try
        {
            Console.WriteLine("\nPróba wypożyczenia ponad limit...");
            rentalService.RentDevice(student1.Id, camera1.Id, today, 2);
        }
        catch (RentalLimitExceededException ex)
        {
            Console.WriteLine($"Złapano oczekiwany błąd: {ex.Message}");
        }

        try
        {
            Console.WriteLine("\nPróba wypożyczenia sprzętu, który jest w naprawie...");
            rentalService.MarkDeviceAsInMaintenance(laptop2.Id);
            rentalService.RentDevice(employee1.Id, laptop2.Id, today, 5);
        }
        catch (DeviceUnavailableException ex)
        {
            Console.WriteLine($"Złapano oczekiwany błąd: {ex.Message}");
        }
        
        try
        {
            Console.WriteLine("\nZwrot sprzętu w terminie...");
            var onTimeRental = rentals.First(r => r.User.Id == student1.Id && r.Device.Id == projector1.Id);
            rentalService.ReturnDevice(onTimeRental.Id, onTimeRental.DueDate);
            
            Console.WriteLine($"Zwrócono w terminie: {onTimeRental.Device.Name}. Naliczona kara: {onTimeRental.PenaltyFee:C}");
        }
        catch (DomainException ex) 
        { 
            Console.WriteLine($"Błąd: {ex.Message}"); 
        }
        
        try
        {
            Console.WriteLine("\nSymulacja opóźnionego zwrotu...");
            var activeRental = rentals.First(r => r.User.Id == student1.Id && r.Device.Id == laptop1.Id);
            
            var lateReturnDate = activeRental.DueDate.AddDays(3);
            rentalService.ReturnDevice(activeRental.Id, lateReturnDate);
            
            Console.WriteLine($"Zwrócono po terminie: {activeRental.Device.Name}. Naliczona kara: {activeRental.PenaltyFee:C}");
            Console.WriteLine($"(3 dni opóźnienia * (17 zł bazy + 1% z {activeRental.Device.Price:C} wartości sprzętu))");
        }
        catch (DomainException ex) 
        { 
            Console.WriteLine($"Błąd: {ex.Message}"); 
        }
        reportService.PrintActiveRentals(student1.Id);
        reportService.PrintOverdueRentals(today.AddDays(5)); 
        reportService.PrintSystemSummary();
    }
}