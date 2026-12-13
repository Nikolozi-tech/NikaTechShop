namespace NikaTechShop.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<CartItem> items { get; set; } = new List<CartItem>();

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    }
}
