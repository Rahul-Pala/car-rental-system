namespace CarRentalSystem.Services;
public static class DiscountService
{
    public static decimal CalculateDiscount(decimal subtotal, bool isMember)
    {
        if (subtotal >= 1000m && isMember)
        {
            return subtotal * 0.20m;
        }
        else if (subtotal >= 500m && isMember)
        {
            return subtotal * 0.10m;
        }
        else
        {
            return 0m;
        }
    }
}

