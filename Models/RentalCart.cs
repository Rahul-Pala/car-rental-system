namespace CarRentalSystem.Models;
public class RentalCart
{
    // Private field
    private readonly List<Rental> _rentals = [];

    // Add rental
    public void AddRental(Rental rental)
    {
        _rentals.Add(rental);
    }

    // Remove rental
    public void RemoveRental(Rental rental)
    {
        _rentals.Remove(rental);
    }

    // Calculate subtotal
    public decimal CalculateSubtotal()
    {
        decimal subtotal = 0m;

        foreach (var rental in _rentals)
        {
            subtotal += rental.CalculateRentalCost();
        }

        return subtotal;
    }

    // Display all rentals
    public void ShowAllRentals()
    {
        foreach (var rental in _rentals)
        {
            rental.ShowRentalDetails();
            Console.WriteLine();
        }
    }

    // Count rentals
    public int GetRentalCount()
    {
        return _rentals.Count;
    }
}