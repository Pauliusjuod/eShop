using Microsoft.EntityFrameworkCore;

namespace eShop.Models
{
    public class StatisticsService
    {
        private readonly AppDbContext context;

        public StatisticsService(AppDbContext context)
        {
            this.context = context;
        }

        public SalesStats GetStats()
        {
            // SQLite nemoka sumuoti decimal tipo reiksmiu duomenu bazeje,
            // todel pirma uzkrauname uzsakymus i atminti ir skaiciuojame C# kode.
            var orders = context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .ToList();

            var items = orders.SelectMany(o => o.Items).ToList();
            var totalRevenue = orders.Sum(o => o.Total);
            var weekAgo = DateTime.Now.AddDays(-7);

            return new SalesStats
            {
                OrderCount = orders.Count,
                ItemsSold = items.Count,
                TotalRevenue = totalRevenue,
                AverageOrder = orders.Count > 0 ? totalRevenue / orders.Count : 0,
                Last7DaysRevenue = orders.Where(o => o.OrderDate >= weekAgo).Sum(o => o.Total),
                TopProducts = items
                    .GroupBy(i => i.ProductName)
                    .Select(g => new ProductSales
                    {
                        Name = g.Key,
                        Quantity = g.Count(),
                        Revenue = g.Sum(i => i.Price)
                    })
                    .OrderByDescending(p => p.Quantity)
                    .ThenByDescending(p => p.Revenue)
                    .Take(5)
                    .ToList(),
                RecentOrders = orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(10)
                    .ToList()
            };
        }
    }
}