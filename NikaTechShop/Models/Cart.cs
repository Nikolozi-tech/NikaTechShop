namespace NikaTechShop.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Product must be loaded for every item.
        public decimal GetTotalAmount()
        {
            return Items.Sum(item => item.GetLineTotal());
        }
    }
}
