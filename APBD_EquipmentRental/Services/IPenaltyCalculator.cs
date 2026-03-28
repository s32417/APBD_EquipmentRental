using APBD_EquipmentRental.Domain.Rentals;

namespace APBD_EquipmentRental.Services;

public interface IPenaltyCalculator
{
    decimal CalculatePenalty(Rental rental, DateTime actualReturnDate);
}