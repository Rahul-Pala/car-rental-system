namespace CarRentalSystem.Payments;

public class PayPal : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid ${amount:F2} using PayPal.");
    }
}