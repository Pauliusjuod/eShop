namespace eShop.Models
{
    public class SalesStats
    {
        public decimal TotalRevenue { get; set; }
        public decimal Last7DaysRevenue { get; set; }
        public decimal AverageOrder { get; set; }
        public int OrderCount { get; set; }
        public int ItemsSold { get; set; }
        public List<ProductSales> TopProducts { get; set; } = new();
        public List<Order> RecentOrders { get; set; } = new();
    }

    public class ProductSales
    {
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }
}