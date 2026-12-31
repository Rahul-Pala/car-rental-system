# Car Rental System

A C# console application built using .NET 10 that demonstrates
object-oriented programming, rental management, dynamic pricing,
membership discounts and simulated payment processing.

## Features

- Customer management
- Multiple vehicle categories
- Rental cost calculations
- Shopping cart management
- Membership discounts
- Input validation
- Multiple simulated payment methods
- Rental receipt generation

## Technologies

- C#
- .NET 10
- Git and GitHub
- Visual Studio Code

## Object-Oriented Programming Concepts

| Concept | Implementation |
|---|---|
| Encapsulation | Private setters and input validation |
| Inheritance | Vehicle classes inherit from Car |
| Polymorphism | Category-specific rental pricing |
| Abstraction | Abstract Car class |
| Interfaces | IPayment interface |
| Dependency Injection | Constructor injection in PaymentService |
| Static Methods | DiscountService and ReceiptService |
| Collections | List<Car> and List<Rental> |

## Vehicle Pricing

| Vehicle Type | Pricing Rule |
|---|---|
| Standard | Base daily rate |
| Luxury | 20% surcharge |
| Electric | 10% discount |
| Sports | 30% surcharge |

## Membership Discounts

| Rental Subtotal | Member Discount |
|---|---|
| Below $500 | 0% |
| $500 to under $1,000 | 10% |
| $1,000 and above | 20% |

Non-members receive no membership discount.

## Project Structure

```text
CarRentalSystem
├── Models
│   ├── Car.cs
│   ├── StandardCar.cs
│   ├── LuxuryCar.cs
│   ├── ElectricCar.cs
│   ├── SportsCar.cs
│   ├── Customer.cs
│   ├── Rental.cs
│   └── RentalCart.cs
├── Payments
│   ├── IPayment.cs
│   ├── CreditCard.cs
│   ├── PayPal.cs
│   └── Cash.cs
├── Services
│   ├── DiscountService.cs
│   ├── PaymentService.cs
│   └── ReceiptService.cs
├── Program.cs
└── CarRentalSystem.csproj
```

## Getting Started

### Prerequisites

- .NET 10 SDK

### Installation

Clone the repository:

```bash
git clone https://github.com/Rahul-Pala/car-rental-system.git
```

Navigate to the project:

```bash
cd car-rental-system
```

Run the application:

```bash
dotnet run
```

## Example Output

```text
Total Rentals: 2
Subtotal: $900.00
Discount: $90.00
Final Total: $810.00
```

## Current Limitations

- Data is stored in memory.
- Payments are simulated.
- Rental scenarios are predefined.

## Future Improvements

- Interactive console menu
- Database integration using Entity Framework Core
- ASP.NET Core Web API
- React frontend
- Automated unit testing
- Azure deployment

## Author

Rahul Pala

GitHub: https://github.com/Rahul-Pala