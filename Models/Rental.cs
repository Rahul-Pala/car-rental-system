namespace CarRentalSystem.Models;
public class Rental
{
    // Properties
    public Car RentedCar { get; set; }
    public Customer Renter { get; set; }
    public int RentalDays { get; private set; }

    // Constructor
    public Rental(Car car, Customer customer, int rentalDays)
    {
        if (rentalDays <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rentalDays),
                "Rental days must be greater than zero."
            );
        }

        RentedCar = car;
        Renter = customer;
        RentalDays = rentalDays;
    }

    // Update rental days
    public void UpdateRentalDays(int newDays)
    {
        if (newDays > 0)
        {
            RentalDays = newDays;
            Console.WriteLine("Rental days updated successfully.");
        }
        else
        {
            Console.WriteLine("Rental days must be greater than zero.");
        }
    }

    // Calculate individual rental cost
    public decimal CalculateRentalCost()
    {
        return RentedCar.CalculateDailyRate() * RentalDays;
    }

    // Display rental details
    public void ShowRentalDetails()
    {
        Console.WriteLine($"Customer: {Renter.Name}");
        Console.WriteLine($"Car Brand: {RentedCar.Brand}");
        Console.WriteLine($"Car Model: {RentedCar.Model}");
        Console.WriteLine($"Original Daily Rate: ${RentedCar.DailyRate:F2}");
        Console.WriteLine($"Adjusted Daily Rate: ${RentedCar.CalculateDailyRate():F2}");
        Console.WriteLine($"Rental Days: {RentalDays}");
        Console.WriteLine($"Rental Cost: ${CalculateRentalCost():F2}");
    }
}