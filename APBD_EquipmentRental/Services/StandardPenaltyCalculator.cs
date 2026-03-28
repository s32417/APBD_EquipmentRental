using APBD_EquipmentRental.Domain.Rentals;

namespace APBD_EquipmentRental.Services;

public class StandardPenaltyCalculator : IPenaltyCalculator
{
    private readonly decimal _dailyPenaltyRate;

    public StandardPenaltyCalculator(decimal dailyPenaltyRate = 10.0m)
    {
        _dailyPenaltyRate = dailyPenaltyRate;
    }

    public decimal CalculatePenalty(Rental rental, DateTime actualReturnDate)
    {
        if (actualReturnDate <= rental.DueDate) 
        {
            return 0;
        }

        int lateDays = (actualReturnDate - rental.DueDate).Days;
        if (lateDays <= 0) 
        {
            return 0;
        }

        decimal equipmentValueRate = rental.Device.Price * 0.01m;
        return lateDays * (_dailyPenaltyRate + equipmentValueRate);
    }
}