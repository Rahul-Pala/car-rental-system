namespace CarRentalSystem.Payments;
public class CreditCard : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid ${amount:F2} using Credit Card.");
    }
}
