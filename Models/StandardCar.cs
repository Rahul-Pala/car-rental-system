
namespace CarRentalSystem.Models;
public class StandardCar : Car
{
    // Constructor
    public StandardCar(string brand, string model, decimal dailyRate)
        : base(brand, model, dailyRate)
    {
    }

    public override decimal CalculateDailyRate()
    {
        return DailyRate;
    }
}
