using CarRentalSystem.Models;

namespace CarRentalSystem.Services;
public static class ReceiptService
{
    public static void PrintReceipt(Customer customer, RentalCart cart)
    {
        decimal subtotal = cart.CalculateSubtotal();

        decimal discount = DiscountService.CalculateDiscount(
            subtotal,
            customer.IsMember
        );

        decimal finalTotal = subtotal - discount;

        Console.WriteLine("================================");
        Console.WriteLine("       CAR RENTAL SYSTEM");
        Console.WriteLine("================================");

        Console.WriteLine();

        customer.ShowCustomerDetails();

        Console.WriteLine();
        Console.WriteLine("---------- RENTALS ----------");

        cart.ShowAllRentals();

        Console.WriteLine("---------- SUMMARY ----------");

        Console.WriteLine($"Total Rentals: {cart.GetRentalCount()}");
        Console.WriteLine($"Subtotal: ${subtotal:F2}");
        Console.WriteLine($"Discount: ${discount:F2}");
        Console.WriteLine($"Final Total: ${finalTotal:F2}");

        Console.WriteLine();
        Console.WriteLine("Thank you for choosing us!");
        Console.WriteLine("================================");
    }
}