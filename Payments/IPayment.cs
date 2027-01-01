namespace CarRentalSystem.Payments;
public interface IPayment
{
    void Pay(decimal amount);
}