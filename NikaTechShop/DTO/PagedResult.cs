namespace NikaTechShop.DTO
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)pageSize);

    }
}
