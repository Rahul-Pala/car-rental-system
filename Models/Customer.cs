namespace CarRentalSystem.Models;
public class Customer
{
    // Properties
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsMember { get; set; }

    // Constructor
    public Customer(string name, int age, bool isMember)
    {
        Name = name;
        Age = age;
        IsMember = isMember;
    }

    // Display customer details
    public void ShowCustomerDetails()
    {
        Console.WriteLine($"Customer Name: {Name}");
        Console.WriteLine($"Customer Age: {Age}");
        Console.WriteLine($"Member: {IsMember}");
    }
}