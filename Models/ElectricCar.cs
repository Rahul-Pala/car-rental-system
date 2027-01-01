namespace CarRentalSystem.Models;
public class ElectricCar : Car
{
    // Constructor
    public ElectricCar(string brand, string model, decimal dailyRate)
        : base(brand, model, dailyRate)
    {
    }

    // Override parent method
    public override decimal CalculateDailyRate()
    {
        return DailyRate * 0.90m;
    }
}