namespace CarRentalSystem.Models;
public class SportsCar : Car
{
    // Constructor
    public SportsCar (string brand, string model, decimal dailyRate)
        : base(brand, model, dailyRate)
    {
    }

    // Override parent method
    public override decimal CalculateDailyRate()
    {
        return DailyRate * 1.30m;
    }
}