namespace NikaTechShop.Models
{
    // Stored as text in the database (see OrderConfiguration), so the column stays readable.
    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }
}
