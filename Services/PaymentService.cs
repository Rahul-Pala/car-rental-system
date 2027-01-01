using CarRentalSystem.Payments;

namespace CarRentalSystem.Services;
public class PaymentService
{
    // Private field
    private readonly IPayment _payment;

    // Constructor - Dependency Injection
    public PaymentService(IPayment payment)
    {
        _payment = payment;
    }

    // Process payment
    public void ProcessPayment(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid payment amount.");
            return;
        }

        Console.WriteLine("Processing payment...");

        _payment.Pay(amount);

        Console.WriteLine("Payment completed successfully.");
    }
}