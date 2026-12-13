
namespace NikaTechShop.DTO.Orders
{
    public class OrderResponse
    {
        public int OrderId { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<OrderItemResponse> Items { get; set; } = new();
    }
}
