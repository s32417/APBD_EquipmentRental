namespace APBD_EquipmentRental.Exceptions;

public class RentalLimitExceededException : DomainException
{
    public RentalLimitExceededException() : base("Limit wypożyczeń przekroczony.") { } 
}
