using System.Formats.Asn1;
using System.Runtime.InteropServices.Marshalling;
using CarRentalSystem.Models;
using CarRentalSystem.Payments;
using CarRentalSystem.Services;

// Create cars
Car car1 = new StandardCar("Toyota", "Corolla", 60m);
Car car2 = new StandardCar("Honda", "Civic", 70m);
Car car3 = new LuxuryCar("BMW", "X5", 150m);
Car car4 = new StandardCar("Kia", "Sportage", 90m);
Car car5 = new ElectricCar("Tesla", "Model 3", 100m);
Car car6 = new SportsCar("Porsche", "911", 200m);

// Update daily rate
car1.UpdateDailyRate(80m);

// Create customer
Customer customer1 = new Customer("Rahul", 36, true);

// Create rentals
Rental rental1 = new Rental(car1, customer1, 3);
Rental rental2 = new Rental(car3, customer1, 4);
Rental rental3 = new Rental(car5, customer1, 2);

// Update rental days
rental1.UpdateRentalDays(5);

// Create rental cart
RentalCart cart = new RentalCart();

// Add rentals
cart.AddRental(rental1);
cart.AddRental(rental2);
cart.AddRental(rental3);

// Remove rental
cart.RemoveRental(rental1);

// Calculate final amount
decimal orderSubtotal = cart.CalculateSubtotal();

decimal discountAmount = DiscountService.CalculateDiscount(
    orderSubtotal,
    customer1.IsMember
);

decimal finalTotal = orderSubtotal - discountAmount;

// Dependency injection
IPayment paymentMethod = new Cash();

PaymentService paymentService = new PaymentService(paymentMethod);

// Process simulated payment
paymentService.ProcessPayment(finalTotal);

Console.WriteLine();

// Print receipt
ReceiptService.PrintReceipt(customer1, cart);