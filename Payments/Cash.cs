namespace CarRentalSystem.Payments;
public class Cash : IPayment
{
    public void Pay(decimal amount)
    {
         Console.WriteLine($"Paid ${amount:F2} using Cash.");
    }
}