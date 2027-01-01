namespace CarRentalSystem.Models;
public class LuxuryCar : Car
{
    // Constructor
    public LuxuryCar(string brand, string model, decimal dailyRate)
        : base(brand, model, dailyRate)
    {
    }

    // Override parent method
    public override decimal CalculateDailyRate()
    {
        return DailyRate * 1.20m;
    }
}