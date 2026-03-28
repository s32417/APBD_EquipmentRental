using APBD_EquipmentRental.Domain.Users;
using APBD_EquipmentRental.Domain.Equipment;

namespace APBD_EquipmentRental.Domain.Rentals;

public class Rental
{
    public Guid Id {get; private set;}
    public User User {get; private set;}
    public Device Device {get; private set;}
    public DateTime RentDate {get; private set;}
    public DateTime DueDate {get; private set;}
    public DateTime? ReturnDate {get; private set;}
    public decimal PenaltyFee {get; private set;}

    public bool IsActive => ReturnDate == null;
    

    public Rental(User user, Device device, DateTime rentDate, DateTime dueDate)
    {
        Id = Guid.NewGuid();
        User = user;
        Device = device;
        RentDate = rentDate;
        DueDate = dueDate;
        PenaltyFee = 0;
    }

    public bool IsOverdue(DateTime currentDate)
    {
        return IsActive && currentDate > DueDate;
    }
    
    public void MarkAsReturned(DateTime returnDate, decimal penaltyFee)
    {
        ReturnDate = returnDate;
        PenaltyFee = penaltyFee;
    }
}

