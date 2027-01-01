namespace CarRentalSystem.Models;
public abstract class Car
{
    // Properties
    public string Brand { get; set; }
    public string Model { get; set; }
    public decimal DailyRate { get; private set; }
    public bool IsAvailable { get; set; }

    // Constructor
    protected Car(string brand, string model, decimal dailyRate)
    {
        if (dailyRate <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dailyRate),
                "Daily rate must be greater than zero."
            );
        }

        Brand = brand;
        Model = model;
        DailyRate = dailyRate;
        IsAvailable = true;
    }

    // Update daily rate
    public void UpdateDailyRate(decimal newRate)
    {
        if (newRate > 0)
        {
            DailyRate = newRate;
            Console.WriteLine("Daily rate updated successfully.");
        }
        else
        {
            Console.WriteLine("Daily rate must be greater than zero.");
        }
    }

    // Abstract method
    public abstract decimal CalculateDailyRate();

    // Normal method
    public void ShowDetails()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Original Daily Rate: ${DailyRate:F2}");
        Console.WriteLine($"Adjusted Daily Rate: ${CalculateDailyRate():F2}");
        Console.WriteLine($"Available: {IsAvailable}");
    }
}
